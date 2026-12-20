using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020001B0 RID: 432
public class LoadItemById : MonoBehaviour
{
	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000734 RID: 1844 RVA: 0x0002337C File Offset: 0x0002157C
	public bool AreRequirementsMet
	{
		get
		{
			using (List<InteractionRequirement>.Enumerator enumerator = this.Requirements.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsRequirementMet(Session.MyPlayerData))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x000233DC File Offset: 0x000215DC
	private void Start()
	{
		this.UpdateState();
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x000233E4 File Offset: 0x000215E4
	private void OnEnable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated += this.OnRequirementUpdated;
		}
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x00023440 File Offset: 0x00021640
	private void OnDisable()
	{
		foreach (InteractionRequirement interactionRequirement in this.Requirements)
		{
			interactionRequirement.Updated -= this.OnRequirementUpdated;
		}
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x0002349C File Offset: 0x0002169C
	private void OnRequirementUpdated()
	{
		this.UpdateState();
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x000234A4 File Offset: 0x000216A4
	private void UpdateState()
	{
		if (!this.AreRequirementsMet)
		{
			if (this.itemGO != null)
			{
				this.itemGO.SetActive(false);
			}
			return;
		}
		if (this.itemGO != null)
		{
			this.itemGO.SetActive(true);
			return;
		}
		base.StartCoroutine(this.SendGetItemsRequest(this.Id));
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x00023502 File Offset: 0x00021702
	private IEnumerator SendGetItemsRequest(int id)
	{
		if (this.isLoading)
		{
			yield break;
		}
		this.isLoading = true;
		WWWForm form = new WWWForm();
		form.AddField("IDs", this.Id.ToString());
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/GetItems", form))
		{
			string errorTitle = "Get Items Load Failed!";
			string friendlyMsg = "Failed to connect to the server.";
			string customContext = "ID: " + id.ToString();
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					this.item = JsonConvert.DeserializeObject<List<Item>>(www.downloadHandler.text)[0];
				}
				catch (Exception ex)
				{
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, form, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
				this.assetBundleLoader = AssetBundleManager.LoadAssetBundle(this.item.bundle, null);
				yield return this.assetBundleLoader;
				if (!string.IsNullOrEmpty(this.assetBundleLoader.Error))
				{
					yield break;
				}
				AssetBundleRequest abr = this.assetBundleLoader.Asset.LoadAssetAsync<GameObject>(this.item.AssetName);
				yield return abr;
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(abr.asset as GameObject, base.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.layer = 0;
				this.itemGO = gameObject;
				abr = null;
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		this.isLoading = false;
		yield break;
		yield break;
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x00023518 File Offset: 0x00021718
	private void OnDestroy()
	{
		this.assetBundleLoader.Dispose();
	}

	// Token: 0x040005F7 RID: 1527
	public int Id;

	// Token: 0x040005F8 RID: 1528
	public List<InteractionRequirement> Requirements = new List<InteractionRequirement>();

	// Token: 0x040005F9 RID: 1529
	private AssetBundleLoader assetBundleLoader;

	// Token: 0x040005FA RID: 1530
	private Item item;

	// Token: 0x040005FB RID: 1531
	private GameObject itemGO;

	// Token: 0x040005FC RID: 1532
	private bool isLoading;
}
