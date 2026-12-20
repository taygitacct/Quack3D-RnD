using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020002D2 RID: 722
public class ApopDownloader : MonoBehaviour
{
	// Token: 0x14000023 RID: 35
	// (add) Token: 0x060015AD RID: 5549 RVA: 0x00083A3C File Offset: 0x00081C3C
	// (remove) Token: 0x060015AE RID: 5550 RVA: 0x00083A70 File Offset: 0x00081C70
	public static event Action<List<NPCIA>> LoadEnd;

	// Token: 0x060015AF RID: 5551 RVA: 0x00083AA3 File Offset: 0x00081CA3
	private void Awake()
	{
		ApopDownloader.mInstance = this;
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x00083AAB File Offset: 0x00081CAB
	private void OnDestroy()
	{
		ApopDownloader.mInstance = null;
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x00083AB3 File Offset: 0x00081CB3
	public static void Init(Transform parent)
	{
		GameObject gameObject = new GameObject("ApopLoader");
		gameObject.transform.SetParent(parent);
		gameObject.AddComponent<ApopDownloader>();
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x00083AD1 File Offset: 0x00081CD1
	public static void GetApops(List<int> ids, Action<List<NPCIA>> setApops)
	{
		if (ApopDownloader.mInstance != null)
		{
			ApopDownloader.mInstance.GetApopsByIds(ids, setApops);
		}
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x00083AEC File Offset: 0x00081CEC
	private void GetApopsByIds(List<int> ids, Action<List<NPCIA>> setApops)
	{
		List<int> list = new List<int>();
		List<NPCIA> list2 = (from id in ids
		select ApopMap.GetApop(id)).ToList<NPCIA>();
		if (list2.All((NPCIA x) => x != null))
		{
			if (setApops != null)
			{
				setApops(list2);
			}
			return;
		}
		foreach (int num in ids)
		{
			if (ApopMap.GetApop(num) == null && !this.fetchingApopIds.Contains(num))
			{
				list.Add(num);
			}
		}
		this.apopRequests.Add(new ApopRequest(ids, setApops));
		Debug.Log("ApopRequests count + " + this.apopRequests.Count.ToString());
		if (list.Count > 0)
		{
			base.StartCoroutine(this.WaitForRequestApops(list));
		}
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x00083C00 File Offset: 0x00081E00
	private IEnumerator WaitForRequestApops(List<int> request)
	{
		request.ForEach(delegate(int apopId)
		{
			this.fetchingApopIds.Add(apopId);
		});
		Debug.Log("Downloading: " + string.Join<int>(",", request));
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Game/GetApops?IDs=" + string.Join<int>(",", request)))
		{
			string errorTitle = "Loading Error";
			string friendlyMsg = "Failed to load menu data.";
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError || www.isNetworkError || www.error != null)
			{
				this.OnDownloadFailed(request);
			}
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				Debug.Log("WWW Ok!: " + www.downloadHandler.text);
				List<NPCIA> list = null;
				try
				{
					list = ApopMap.BuildApops(JsonConvert.DeserializeObject<List<ApopData>>(www.downloadHandler.text));
				}
				catch (Exception ex)
				{
					this.OnDownloadFailed(request);
					ApopDownloader.NotifyLoadEnd(null);
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
				if (list != null)
				{
					request.ForEach(delegate(int apopId)
					{
						this.fetchingApopIds.Remove(apopId);
					});
					this.AnswerRequests();
					ApopDownloader.NotifyLoadEnd(list);
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x00083C18 File Offset: 0x00081E18
	private void AnswerRequests()
	{
		List<NPCIA> list = ApopMap.GetAllApops().ToList<NPCIA>();
		List<int> allLoadedApopIds = (from npcia in list
		select npcia.ID).ToList<int>();
		this.apopRequests.RemoveAll((ApopRequest ar) => ar.IsOwnerDestroyed);
		Func<int, bool> <>9__4;
		List<ApopRequest> completed = this.apopRequests.FindAll(delegate(ApopRequest ar)
		{
			IEnumerable<int> ids = ar.ids;
			Func<int, bool> predicate;
			if ((predicate = <>9__4) == null)
			{
				predicate = (<>9__4 = ((int reqApopId) => allLoadedApopIds.Contains(reqApopId)));
			}
			return ids.All(predicate);
		});
		this.apopRequests.RemoveAll((ApopRequest ar) => completed.Contains(ar));
		Debug.Log("ApopRequests count - " + this.apopRequests.Count.ToString());
		using (List<ApopRequest>.Enumerator enumerator = completed.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ApopRequest ar = enumerator.Current;
				ar.IsComplete = true;
				try
				{
					Action<List<NPCIA>> setApops = ar.SetApops;
					if (setApops != null)
					{
						setApops(list.FindAll((NPCIA npcia) => ar.ids.Contains(npcia.ID)));
					}
				}
				catch (Exception ex)
				{
					ApopDownloader.ReportCallbackError(ex, "Apop IDs: " + string.Join<int>(",", ar.ids));
				}
			}
		}
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x00083DA0 File Offset: 0x00081FA0
	private void OnDownloadFailed(List<int> request)
	{
		request.ForEach(delegate(int apopId)
		{
			this.fetchingApopIds.Remove(apopId);
		});
		Func<int, bool> <>9__2;
		this.apopRequests.RemoveAll(delegate(ApopRequest ar)
		{
			IEnumerable<int> ids = ar.ids;
			Func<int, bool> predicate;
			if ((predicate = <>9__2) == null)
			{
				predicate = (<>9__2 = ((int apopId) => request.Contains(apopId)));
			}
			return ids.Any(predicate);
		});
		Debug.Log("ApopRequests count - " + this.apopRequests.Count.ToString());
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x00083E14 File Offset: 0x00082014
	private static void NotifyLoadEnd(List<NPCIA> npcias)
	{
		try
		{
			Action<List<NPCIA>> loadEnd = ApopDownloader.LoadEnd;
			if (loadEnd != null)
			{
				loadEnd(npcias);
			}
		}
		catch (Exception ex)
		{
			ApopDownloader.ReportCallbackError(ex, "ApopDownloader.LoadEnd");
		}
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x00083E50 File Offset: 0x00082050
	private static void ReportCallbackError(Exception ex, string context)
	{
		if (ErrorReporting.Instance == null)
		{
			Debug.LogException(ex);
			return;
		}
		ErrorReporting.Instance.ReportError("Apop Callback Error", "", ex.Message, null, context, ex, false, null, MessageBoxWithDetails.Type.Status);
	}

	// Token: 0x0400105F RID: 4191
	private static ApopDownloader mInstance;

	// Token: 0x04001060 RID: 4192
	private List<ApopRequest> apopRequests = new List<ApopRequest>();

	// Token: 0x04001061 RID: 4193
	private HashSet<int> fetchingApopIds = new HashSet<int>();
}
