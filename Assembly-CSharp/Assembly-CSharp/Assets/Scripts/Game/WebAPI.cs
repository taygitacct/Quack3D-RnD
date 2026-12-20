using System;
using System.Collections;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace Assets.Scripts.Game
{
	// Token: 0x0200080B RID: 2059
	public class WebAPI
	{
		// Token: 0x060038E5 RID: 14565 RVA: 0x001869B6 File Offset: 0x00184BB6
		private static IEnumerator HandleResponse<T>(UnityWebRequest www, string friendlyMsg, Action<T> callback, Action<float> loaderCallback)
		{
			string customContext = "URL: " + www.url;
			string errorTitle = "Loading Error";
			if (loaderCallback != null)
			{
				UnityWebRequestAsyncOperation request = www.SendWebRequest();
				while (!request.isDone)
				{
					loaderCallback(request.progress);
					yield return null;
				}
				request = null;
			}
			else
			{
				yield return www.SendWebRequest();
			}
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			try
			{
				T obj = JsonConvert.DeserializeObject<T>(www.downloadHandler.text);
				if (callback != null)
				{
					callback(obj);
				}
				yield break;
			}
			catch (Exception ex)
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			yield break;
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x001869DA File Offset: 0x00184BDA
		public static IEnumerator Get<T>(string link, string friendlyMsg, Action<T> callback, Action<float> loaderCallback = null)
		{
			using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + link))
			{
				yield return WebAPI.HandleResponse<T>(www, friendlyMsg, callback, loaderCallback);
			}
			UnityWebRequest www = null;
			yield break;
			yield break;
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x001869FE File Offset: 0x00184BFE
		public static IEnumerator Post<T>(string link, string friendlyMsg, WWWForm form, Action<T> callback, Action<float> loaderCallback = null)
		{
			using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + link, form))
			{
				yield return WebAPI.HandleResponse<T>(www, friendlyMsg, callback, loaderCallback);
			}
			UnityWebRequest www = null;
			yield break;
			yield break;
		}
	}
}
