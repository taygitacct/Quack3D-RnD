using System;
using System.Collections;
using System.Collections.Generic;
using CinemaDirector;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020001B1 RID: 433
public class LoadNpcOnActorTracks : MonoBehaviour
{
	// Token: 0x0600073D RID: 1853 RVA: 0x00023538 File Offset: 0x00021738
	public void Awake()
	{
		base.StartCoroutine(this.LoadNPC());
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x00023547 File Offset: 0x00021747
	private IEnumerator LoadNPC()
	{
		Dictionary<int, EntityAsset> dictionary = new Dictionary<int, EntityAsset>();
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Utilities/GetAllNPCAssetData?idtosplit=" + this.ID.ToString()))
		{
			string errorTitle = "Loading Error";
			string friendlyMsg = "Failed to load NPC data";
			string customContext = "idtosplit: " + this.ID.ToString();
			yield return www.SendWebRequest();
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
				dictionary = JsonConvert.DeserializeObject<Dictionary<int, EntityAsset>>(www.downloadHandler.text);
			}
			catch (Exception ex)
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		if (!dictionary.ContainsKey(this.ID))
		{
			yield break;
		}
		EntityAsset entityAsset = dictionary[this.ID];
		AssetController assetController = (entityAsset.gender == "N") ? base.gameObject.AddComponent<NPCAssetController>() : base.gameObject.AddComponent<PlayerAssetController>();
		assetController.Init(entityAsset, null);
		yield return assetController.LoadAsset(false);
		using (List<ActorTrackGroup>.Enumerator enumerator = this.TrackGroups.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ActorTrackGroup actorTrackGroup = enumerator.Current;
				actorTrackGroup.Actor = assetController.currentAsset.transform;
				if (actorTrackGroup.Cutscene.State != Cutscene.CutsceneState.Inactive)
				{
					actorTrackGroup.Initialize();
					actorTrackGroup.SetRunningTime(actorTrackGroup.Cutscene.RunningTime);
				}
			}
			yield break;
		}
		yield break;
		yield break;
	}

	// Token: 0x040005FD RID: 1533
	public int ID;

	// Token: 0x040005FE RID: 1534
	public List<ActorTrackGroup> TrackGroups;
}
