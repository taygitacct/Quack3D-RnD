using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000298 RID: 664
public class DeviceTracking : MonoBehaviour
{
	// Token: 0x17000269 RID: 617
	// (get) Token: 0x06001318 RID: 4888 RVA: 0x0006FE4F File Offset: 0x0006E04F
	public static DeviceTracking Instance
	{
		get
		{
			return DeviceTracking.instance;
		}
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x0006FE56 File Offset: 0x0006E056
	public void Awake()
	{
		DeviceTracking.instance = this;
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x0006FE60 File Offset: 0x0006E060
	private void Update()
	{
		if (DeviceTracking.wwwList.Count > 0 && !DeviceTracking.processingList)
		{
			DeviceTracking.processingList = true;
			List<WWWForm> listClone = new List<WWWForm>(DeviceTracking.wwwList);
			DeviceTracking.wwwList.Clear();
			base.StartCoroutine(this.ProcessList(listClone));
		}
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x0006FEAA File Offset: 0x0006E0AA
	private IEnumerator ProcessList(List<WWWForm> listClone)
	{
		foreach (WWWForm formData in listClone)
		{
			using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/RecordDeviceEvent", formData))
			{
				yield return www.SendWebRequest();
			}
			UnityWebRequest www = null;
		}
		List<WWWForm>.Enumerator enumerator = default(List<WWWForm>.Enumerator);
		DeviceTracking.processingList = false;
		yield break;
		yield break;
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x0006FEBC File Offset: 0x0006E0BC
	public void RecordDeviceEvent(DeviceTracking.DeviceEvent deviceEvent)
	{
		if (!Main.EnvironmentsInitialized)
		{
			Debug.Log("Environments must be initialized to call RecordDeviceEvent");
			return;
		}
		if (this.EventComplete(deviceEvent))
		{
			return;
		}
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("DeviceUniqueIdentifier", SystemInfo.deviceUniqueIdentifier);
		wwwform.AddField("DeviceEvent", (int)deviceEvent);
		DeviceTracking.wwwList.Add(wwwform);
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x0006FF14 File Offset: 0x0006E114
	public UnityWebRequest RecordDeviceData(string AppsFlyerID)
	{
		if (!Main.EnvironmentsInitialized)
		{
			Debug.LogError("Environments must be initialized to call RecordDeviceData");
			return null;
		}
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("DeviceUniqueIdentifier", SystemInfo.deviceUniqueIdentifier);
		wwwform.AddField("DeviceType", SystemInfo.deviceType.ToString());
		wwwform.AddField("DeviceModel", this.TrimBrackets(SystemInfo.deviceModel));
		wwwform.AddField("OperatingSystem", this.TrimBrackets(SystemInfo.operatingSystem));
		wwwform.AddField("ProcessorType", SystemInfo.processorType);
		wwwform.AddField("ProcessorCount", SystemInfo.processorCount);
		wwwform.AddField("ProcessorFrequency", SystemInfo.processorFrequency);
		wwwform.AddField("MaxTextureSize", SystemInfo.maxTextureSize);
		wwwform.AddField("SystemMemorySize", SystemInfo.systemMemorySize);
		wwwform.AddField("GraphicsMemorySize", SystemInfo.graphicsMemorySize);
		wwwform.AddField("GraphicsDeviceID", SystemInfo.graphicsDeviceID);
		wwwform.AddField("GraphicsDeviceName", SystemInfo.graphicsDeviceName);
		wwwform.AddField("GraphicsDeviceVendor", SystemInfo.graphicsDeviceVendor);
		wwwform.AddField("GraphicsDeviceVersion", SystemInfo.graphicsDeviceVersion);
		wwwform.AddField("NpotSupport", SystemInfo.npotSupport.ToString());
		wwwform.AddField("Supports2DArrayTextures", Convert.ToInt32(SystemInfo.supports2DArrayTextures));
		wwwform.AddField("Supports3DTextures", Convert.ToInt32(SystemInfo.supports3DTextures));
		wwwform.AddField("SupportsAudio", Convert.ToInt32(SystemInfo.supportsAudio));
		wwwform.AddField("SupportsComputeShaders", Convert.ToInt32(SystemInfo.supportsComputeShaders));
		wwwform.AddField("SupportsCubemapArrayTextures", Convert.ToInt32(SystemInfo.supportsCubemapArrayTextures));
		wwwform.AddField("SupportsImageEffects", 1);
		wwwform.AddField("SupportsLocationService", Convert.ToInt32(SystemInfo.supportsLocationService));
		wwwform.AddField("SupportsMotionVectors", Convert.ToInt32(SystemInfo.supportsMotionVectors));
		wwwform.AddField("SupportsRawShadowDepthSampling", Convert.ToInt32(SystemInfo.supportsRawShadowDepthSampling));
		wwwform.AddField("SupportsSparseTextures", Convert.ToInt32(SystemInfo.supportsSparseTextures));
		wwwform.AddField("AppsFlyerID", AppsFlyerID);
		return UnityWebRequest.Post(Main.WebServiceURL + "/Game/RecordDeviceData", wwwform);
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x0007013C File Offset: 0x0006E33C
	private string TrimBrackets(string msg)
	{
		return msg.Replace("<", "").Replace(">", "");
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x0007015D File Offset: 0x0006E35D
	private bool EventComplete(DeviceTracking.DeviceEvent deviceEvent)
	{
		return Util.BitGet(this.EventBitTracker, (int)deviceEvent);
	}

	// Token: 0x04000DFC RID: 3580
	private static bool processingList = false;

	// Token: 0x04000DFD RID: 3581
	private static List<WWWForm> wwwList = new List<WWWForm>();

	// Token: 0x04000DFE RID: 3582
	public long EventBitTracker;

	// Token: 0x04000DFF RID: 3583
	private static DeviceTracking instance;

	// Token: 0x02000A0F RID: 2575
	public enum DeviceEvent
	{
		// Token: 0x04003FF9 RID: 16377
		Main_SettingsInitialized = 1,
		// Token: 0x04003FFA RID: 16378
		Main_FBManagerInitialized,
		// Token: 0x04003FFB RID: 16379
		Main_LoginManagerInitialized,
		// Token: 0x04003FFC RID: 16380
		Main_LoginStateLoadedOk,
		// Token: 0x04003FFD RID: 16381
		LoginState_StartedOk = 10,
		// Token: 0x04003FFE RID: 16382
		LoginState_VersionAndEnvironmentTextDisplayedOk,
		// Token: 0x04003FFF RID: 16383
		LoginState_DisplayGuestButtonOk,
		// Token: 0x04004000 RID: 16384
		LoginState_AttemptAutoLoginAQ3D,
		// Token: 0x04004001 RID: 16385
		LoginState_AttemptAutoLoginGuest,
		// Token: 0x04004002 RID: 16386
		LoginState_Complete,
		// Token: 0x04004003 RID: 16387
		LoginState_OnAccountCreateClick = 20,
		// Token: 0x04004004 RID: 16388
		LoginState_OnLoginUsernamePasswordClick,
		// Token: 0x04004005 RID: 16389
		LoginState_OnLoginFBClick,
		// Token: 0x04004006 RID: 16390
		LoginState_OnLoginGuestClick,
		// Token: 0x04004007 RID: 16391
		LoginManager_AttemptLoginAQ3D = 30,
		// Token: 0x04004008 RID: 16392
		LoginManager_ResponseSuccessLoginAQ3D,
		// Token: 0x04004009 RID: 16393
		LoginManager_AttemptLoginFacebook,
		// Token: 0x0400400A RID: 16394
		LoginManager_ResponseSuccessLoginFacebook,
		// Token: 0x0400400B RID: 16395
		LoginManager_AttemptLoginGuest,
		// Token: 0x0400400C RID: 16396
		LoginManager_ResponseSuccessLoginGuest,
		// Token: 0x0400400D RID: 16397
		LoginManager_AttemptLoginApple,
		// Token: 0x0400400E RID: 16398
		LoginManager_ResponseSuccessLoginApple,
		// Token: 0x0400400F RID: 16399
		AccountCreate_InitOk = 40,
		// Token: 0x04004010 RID: 16400
		AccountCreate_CreateNewLoginAQ3DClick,
		// Token: 0x04004011 RID: 16401
		AccountCreate_AttemptCreateNewLoginAQ3D,
		// Token: 0x04004012 RID: 16402
		AccountCreate_NewLoginAQ3DCreatedOk,
		// Token: 0x04004013 RID: 16403
		AccountCreate_LinkNewLoginAQ3DToExistingGuest,
		// Token: 0x04004014 RID: 16404
		AccountCreate_DiscardGuestCreateNewLoginAQ3D
	}
}
