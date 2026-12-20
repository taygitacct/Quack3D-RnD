using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x0200025E RID: 606
public class AssetBundleManager : MonoBehaviour
{
	// Token: 0x06001028 RID: 4136 RVA: 0x0005E2C8 File Offset: 0x0005C4C8
	public void Update()
	{
		if (AssetBundleManager.pendingUnloads.Count > 0)
		{
			AssetBundleManager.UnloadExpired();
		}
		if (AssetBundleManager.loads.Count > 0)
		{
			UnityWebRequest[] array = AssetBundleManager.loads.ToArray();
			string errorTitle = "AssetBundle Load Failed";
			foreach (UnityWebRequest unityWebRequest in array)
			{
				string text = "URL: " + unityWebRequest.url;
				if (unityWebRequest.isHttpError || unityWebRequest.isNetworkError || !string.IsNullOrEmpty(unityWebRequest.error))
				{
					text = "CF-Ray: " + unityWebRequest.GetResponseHeader("CF-Ray") + " " + text;
					AssetBundleManager.CallbackError(unityWebRequest.url, unityWebRequest.error);
					ErrorReporting.Instance.ReportError(errorTitle, "Failed to communicate with the server.", unityWebRequest.error, null, text, null, false, null, MessageBoxWithDetails.Type.Status);
					unityWebRequest.Dispose();
					AssetBundleManager.loads.Remove(unityWebRequest);
				}
				else if (unityWebRequest.isDone)
				{
					try
					{
						AssetBundle content = DownloadHandlerAssetBundle.GetContent(unityWebRequest);
						if (content == null)
						{
							text = "CF-Ray: " + unityWebRequest.GetResponseHeader("CF-Ray") + " " + text;
							AssetBundleManager.CallbackError(unityWebRequest.url, "Asset bundle could not be loaded.");
							ErrorReporting.Instance.ReportError(errorTitle, "No bundle found.", "bundle == null", null, text, null, false, null, MessageBoxWithDetails.Type.Status);
						}
						else
						{
							Debug.Log("Load done" + unityWebRequest.url);
							AssetBundleManager.Callback(unityWebRequest.url, new AssetBundleManager.AssetBundleRef(content, unityWebRequest.url));
						}
					}
					catch (Exception ex)
					{
						AssetBundleManager.CallbackError(unityWebRequest.url, ex.Message);
						ErrorReporting.Instance.ReportError(errorTitle, "Unable to process asset bundle.", ex.Message, null, text, ex, false, null, MessageBoxWithDetails.Type.Status);
					}
					unityWebRequest.Dispose();
					AssetBundleManager.loads.Remove(unityWebRequest);
				}
			}
		}
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x0005E4A4 File Offset: 0x0005C6A4
	private static void Callback(string url, AssetBundleManager.AssetBundleRef bundle)
	{
		if (!AssetBundleManager.listeners.ContainsKey(url) || AssetBundleManager.listeners[url].Count == 0)
		{
			Debug.Log("[AssetBundleManager]: Listener Not Found - " + url);
			bundle.assetBundle.Unload(false);
			return;
		}
		AssetBundleManager.assetbundles[url] = bundle;
		List<AssetBundleLoader> list = AssetBundleManager.listeners[url];
		AssetBundleManager.listeners.Remove(url);
		if (list.Count > 0)
		{
			foreach (AssetBundleLoader assetBundleLoader in list)
			{
				bundle.m_ReferencedCount++;
				assetBundleLoader.Complete("", bundle.assetBundle);
			}
		}
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x0005E574 File Offset: 0x0005C774
	private static void CallbackError(string url, string error)
	{
		if (!AssetBundleManager.listeners.ContainsKey(url))
		{
			Debug.Log("Assets.Update() - Key Not Found: " + url);
			return;
		}
		List<AssetBundleLoader> list = AssetBundleManager.listeners[url];
		AssetBundleManager.listeners.Remove(url);
		if (list.Count > 0)
		{
			foreach (AssetBundleLoader assetBundleLoader in list)
			{
				assetBundleLoader.Complete(error, null);
			}
		}
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x0005E600 File Offset: 0x0005C800
	public static AssetBundle GetBundle(string url)
	{
		if (AssetBundleManager.assetbundles.ContainsKey(url))
		{
			return AssetBundleManager.assetbundles[url].assetBundle;
		}
		return null;
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x0005E621 File Offset: 0x0005C821
	public static bool IsLoaded(BundleInfo bundleinfo)
	{
		return bundleinfo != null && !string.IsNullOrEmpty(bundleinfo.FileName) && AssetBundleManager.assetbundles.ContainsKey(AssetBundleLoader.GetFullUrl(bundleinfo));
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x0005E648 File Offset: 0x0005C848
	private static void Unload(string url)
	{
		try
		{
			if (AssetBundleManager.assetbundles.ContainsKey(url))
			{
				AssetBundleManager.AssetBundleRef assetBundleRef = AssetBundleManager.assetbundles[url];
				int num = assetBundleRef.m_ReferencedCount - 1;
				assetBundleRef.m_ReferencedCount = num;
				if (num == 0)
				{
					AssetBundleManager.pendingUnloads[url] = Time.realtimeSinceStartup + 30f;
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogError("Asset Bundle Unload Exception Caught:");
			Debug.LogException(exception);
		}
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x0005E6BC File Offset: 0x0005C8BC
	private static void UnloadExpired()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		AssetBundleManager.expiredUnloads.Clear();
		foreach (KeyValuePair<string, float> keyValuePair in AssetBundleManager.pendingUnloads)
		{
			if (realtimeSinceStartup >= keyValuePair.Value)
			{
				AssetBundleManager.expiredUnloads.Add(keyValuePair.Key);
			}
		}
		foreach (string text in AssetBundleManager.expiredUnloads)
		{
			AssetBundleManager.pendingUnloads.Remove(text);
			try
			{
				AssetBundleManager.AssetBundleRef assetBundleRef;
				if (AssetBundleManager.assetbundles.TryGetValue(text, out assetBundleRef) && assetBundleRef.m_ReferencedCount <= 0)
				{
					Debug.Log("[AssetBundleManager]: Unloading " + text);
					assetBundleRef.assetBundle.Unload(false);
					AssetBundleManager.assetbundles.Remove(text);
				}
			}
			catch (Exception exception)
			{
				Debug.LogError("Asset Bundle Unload Exception Caught:");
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x0005E7E0 File Offset: 0x0005C9E0
	public static void UnloadAll()
	{
		try
		{
			NPCAssetPreloader.Clear();
			AssetBundleManager.pendingUnloads.Clear();
			foreach (AssetBundleManager.AssetBundleRef assetBundleRef in AssetBundleManager.assetbundles.Values.ToList<AssetBundleManager.AssetBundleRef>())
			{
				Debug.Log("[AssetBundleManager]: Unloading " + assetBundleRef.url);
				assetBundleRef.assetBundle.Unload(false);
				AssetBundleManager.assetbundles.Remove(assetBundleRef.url);
				AssetBundleManager.listeners.Remove(assetBundleRef.url);
			}
		}
		catch (Exception exception)
		{
			Debug.LogError("Asset Bundle Unload All Exception Caught:");
			Debug.LogException(exception);
		}
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x0005E8A8 File Offset: 0x0005CAA8
	private static void WWWLoad(AssetBundleLoader request)
	{
		if (!AssetBundleManager.loads.Exists((UnityWebRequest p) => p.url == request.FullUrl))
		{
			Debug.Log("[AssetBundleManager]: WWWLoad - " + request.FullUrl + " " + request.CRC.ToString());
			UnityWebRequest assetBundle;
			if (request.IsLocal)
			{
				assetBundle = UnityWebRequestAssetBundle.GetAssetBundle(request.FullUrl);
				if (assetBundle.url != request.FullUrl)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"[AssetBundleManager]: UnityWebRequest normalised the local bundle URL, so its callbacks will not match. Requested '",
						request.FullUrl,
						"', got '",
						assetBundle.url,
						"'"
					}));
				}
			}
			else
			{
				assetBundle = UnityWebRequestAssetBundle.GetAssetBundle(request.FullUrl, request.Version, (uint)request.CRC);
			}
			assetBundle.SendWebRequest();
			AssetBundleManager.loads.Add(assetBundle);
		}
		if (!AssetBundleManager.listeners.ContainsKey(request.FullUrl))
		{
			AssetBundleManager.listeners.Add(request.FullUrl, new List<AssetBundleLoader>());
		}
		AssetBundleManager.listeners[request.FullUrl].Add(request);
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x0005EA14 File Offset: 0x0005CC14
	public static float GetProgress(AssetBundleLoader request)
	{
		if (AssetBundleManager.assetbundles.ContainsKey(request.FullUrl))
		{
			return 1f;
		}
		foreach (UnityWebRequest unityWebRequest in AssetBundleManager.loads)
		{
			if (unityWebRequest.url == request.FullUrl)
			{
				return unityWebRequest.downloadProgress;
			}
		}
		return 0f;
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x0005EA9C File Offset: 0x0005CC9C
	public static AssetBundleLoader LoadAssetBundle(BundleInfo bundleinfo, Action<AssetBundle> bundle = null)
	{
		AssetBundleLoader assetBundleLoader = new AssetBundleLoader(bundleinfo);
		AssetBundleLoader assetBundleLoader2 = assetBundleLoader;
		assetBundleLoader2.OnComplete = (Action<AssetBundle>)Delegate.Combine(assetBundleLoader2.OnComplete, bundle);
		if (AssetBundleManager.assetbundles.ContainsKey(assetBundleLoader.FullUrl))
		{
			AssetBundleManager.assetbundles[assetBundleLoader.FullUrl].m_ReferencedCount++;
			assetBundleLoader.Complete("", AssetBundleManager.assetbundles[assetBundleLoader.FullUrl].assetBundle);
			return assetBundleLoader;
		}
		AssetBundleManager.WWWLoad(assetBundleLoader);
		return assetBundleLoader;
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x0005EB20 File Offset: 0x0005CD20
	public static void Remove(AssetBundleLoader abl)
	{
		if (AssetBundleManager.listeners.ContainsKey(abl.FullUrl))
		{
			AssetBundleManager.listeners[abl.FullUrl].Remove(abl);
		}
		if (!abl.HoldsReference)
		{
			return;
		}
		abl.HoldsReference = false;
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (AssetBundleManager.assetbundles.TryGetValue(abl.FullUrl, out assetBundleRef) && assetBundleRef.assetBundle == abl.Asset)
		{
			AssetBundleManager.Unload(abl.FullUrl);
		}
	}

	// Token: 0x04000BF5 RID: 3061
	private static List<UnityWebRequest> loads = new List<UnityWebRequest>();

	// Token: 0x04000BF6 RID: 3062
	private static Dictionary<string, AssetBundleManager.AssetBundleRef> assetbundles = new Dictionary<string, AssetBundleManager.AssetBundleRef>();

	// Token: 0x04000BF7 RID: 3063
	private static Dictionary<string, List<AssetBundleLoader>> listeners = new Dictionary<string, List<AssetBundleLoader>>();

	// Token: 0x04000BF8 RID: 3064
	private const float UnloadGraceSeconds = 30f;

	// Token: 0x04000BF9 RID: 3065
	private static Dictionary<string, float> pendingUnloads = new Dictionary<string, float>();

	// Token: 0x04000BFA RID: 3066
	private static readonly List<string> expiredUnloads = new List<string>();

	// Token: 0x020009BC RID: 2492
	private class AssetBundleRef
	{
		// Token: 0x06003FF6 RID: 16374 RVA: 0x0019E0E6 File Offset: 0x0019C2E6
		public AssetBundleRef(AssetBundle bundle, string url)
		{
			this.assetBundle = bundle;
			this.url = url;
		}

		// Token: 0x04003E33 RID: 15923
		public string url;

		// Token: 0x04003E34 RID: 15924
		public AssetBundle assetBundle;

		// Token: 0x04003E35 RID: 15925
		public int m_ReferencedCount;
	}
}
