using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006E6 RID: 1766
public class UserTracking : MonoBehaviour
{
	// Token: 0x17000501 RID: 1281
	// (get) Token: 0x060033A7 RID: 13223 RVA: 0x0016B080 File Offset: 0x00169280
	// (set) Token: 0x060033A8 RID: 13224 RVA: 0x0016B087 File Offset: 0x00169287
	public static UserTracking Instance { get; private set; }

	// Token: 0x060033A9 RID: 13225 RVA: 0x0016B08F File Offset: 0x0016928F
	public void Awake()
	{
		UserTracking.Instance = this;
	}

	// Token: 0x060033AA RID: 13226 RVA: 0x0016B098 File Offset: 0x00169298
	private void Update()
	{
		if (UserTracking.wwwList.Count > 0 && !UserTracking.processingList)
		{
			UserTracking.processingList = true;
			List<WWWForm> listClone = new List<WWWForm>(UserTracking.wwwList);
			UserTracking.wwwList.Clear();
			base.StartCoroutine(this.ProcessList(listClone));
		}
	}

	// Token: 0x060033AB RID: 13227 RVA: 0x0016B0E2 File Offset: 0x001692E2
	private IEnumerator ProcessList(List<WWWForm> listClone)
	{
		foreach (WWWForm formData in listClone)
		{
			using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/RecordUserEvent", formData))
			{
				yield return www.SendWebRequest();
			}
			UnityWebRequest www = null;
		}
		List<WWWForm>.Enumerator enumerator = default(List<WWWForm>.Enumerator);
		UserTracking.processingList = false;
		yield break;
		yield break;
	}

	// Token: 0x060033AC RID: 13228 RVA: 0x0016B0F4 File Offset: 0x001692F4
	public void RecordUserEvent(UserTracking.UserEvent userEvent)
	{
		if (this.EventComplete(userEvent))
		{
			return;
		}
		if (Session.Account != null)
		{
			WWWForm wwwform = new WWWForm();
			wwwform.AddField("UserID", Session.Account.UserID);
			wwwform.AddField("DeviceUniqueIdentifier", SystemInfo.deviceUniqueIdentifier);
			wwwform.AddField("UserEvent", (int)userEvent);
			UserTracking.wwwList.Add(wwwform);
		}
	}

	// Token: 0x060033AD RID: 13229 RVA: 0x0016B154 File Offset: 0x00169354
	private bool EventComplete(UserTracking.UserEvent userEvent)
	{
		return Util.BitGet(Session.Account.EventBitTracker, (int)userEvent);
	}

	// Token: 0x0400318D RID: 12685
	public static bool Active = false;

	// Token: 0x0400318E RID: 12686
	private static bool processingList = false;

	// Token: 0x0400318F RID: 12687
	private static List<WWWForm> wwwList = new List<WWWForm>();

	// Token: 0x02000DD6 RID: 3542
	public enum UserEvent
	{
		// Token: 0x0400523E RID: 21054
		Login_Success = 1,
		// Token: 0x0400523F RID: 21055
		Login_TemplatesDownloaded,
		// Token: 0x04005240 RID: 21056
		Login_BundlesDownloaded,
		// Token: 0x04005241 RID: 21057
		CharCreate_StartedOk,
		// Token: 0x04005242 RID: 21058
		CharCreate_BaseItemsOk,
		// Token: 0x04005243 RID: 21059
		CharCreate_InitComplete,
		// Token: 0x04005244 RID: 21060
		CharCreate_CharLoadedOk,
		// Token: 0x04005245 RID: 21061
		CharCreate_CreateClicked,
		// Token: 0x04005246 RID: 21062
		CharCreate_CallWebApi,
		// Token: 0x04005247 RID: 21063
		CharCreate_CreateOk,
		// Token: 0x04005248 RID: 21064
		CharCreate_DeserializeOk,
		// Token: 0x04005249 RID: 21065
		CharCreate_AttemptLoadCharSelect,
		// Token: 0x0400524A RID: 21066
		CharSelect_StartedOk = 20,
		// Token: 0x0400524B RID: 21067
		CharSelect_PlayerObjectFound,
		// Token: 0x0400524C RID: 21068
		CharSelect_PlayerAssetControllerLoadStarted,
		// Token: 0x0400524D RID: 21069
		CharSelect_LoadServerListStarted,
		// Token: 0x0400524E RID: 21070
		CharSelect_LoadServerListCompleted,
		// Token: 0x0400524F RID: 21071
		CharSelect_InitServerListOk,
		// Token: 0x04005250 RID: 21072
		CharSelect_PlayClicked,
		// Token: 0x04005251 RID: 21073
		CharSelect_ConnectOkAttemptLoadSceneGame,
		// Token: 0x04005252 RID: 21074
		Game_AwakeOk = 30,
		// Token: 0x04005253 RID: 21075
		Game_StartOk,
		// Token: 0x04005254 RID: 21076
		Game_AttemptMoveToNextCell,
		// Token: 0x04005255 RID: 21077
		Game_LoadMapBundleOk,
		// Token: 0x04005256 RID: 21078
		Game_InstantiateMapOk,
		// Token: 0x04005257 RID: 21079
		Game_LoadSoundBundleOk,
		// Token: 0x04005258 RID: 21080
		Game_InstantiateSoundOk,
		// Token: 0x04005259 RID: 21081
		Game_TransferPadsOk,
		// Token: 0x0400525A RID: 21082
		Game_MachinesOk,
		// Token: 0x0400525B RID: 21083
		Game_NpcsOk,
		// Token: 0x0400525C RID: 21084
		Game_PlayersOk,
		// Token: 0x0400525D RID: 21085
		Game_AttemptOnCellLoaded,
		// Token: 0x0400525E RID: 21086
		Game_OnCellLoadedOk,
		// Token: 0x0400525F RID: 21087
		CharCreate_ZoomedIn = 50,
		// Token: 0x04005260 RID: 21088
		CharCreate_ClientError_NameOffensive,
		// Token: 0x04005261 RID: 21089
		CharCreate_ClientError_NameLength,
		// Token: 0x04005262 RID: 21090
		CharCreate_ServerError_CouldNotValidateUserAccount = 55,
		// Token: 0x04005263 RID: 21091
		CharCreate_ServerError_AlreadyHaveCharacterOnAccount,
		// Token: 0x04005264 RID: 21092
		CharCreate_ServerError_ContainsBadWord,
		// Token: 0x04005265 RID: 21093
		CharCreate_ServerError_NameIsTaken,
		// Token: 0x04005266 RID: 21094
		CharCreate_ServerError_Other,
		// Token: 0x04005267 RID: 21095
		CharSelect_Error_FailedToLoadedServerList
	}
}
