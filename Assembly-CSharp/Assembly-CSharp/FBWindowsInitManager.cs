using System;
using Facebook.Unity;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class FBWindowsInitManager : MonoBehaviour
{
	// Token: 0x060001F4 RID: 500 RVA: 0x0000DC5F File Offset: 0x0000BE5F
	public void InitButton()
	{
		if (!FB.IsInitialized)
		{
			FB.Init(new InitDelegate(this.InitCallback), new HideUnityDelegate(this.OnHideUnity), null);
			return;
		}
		FB.ActivateApp();
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x0000DC8C File Offset: 0x0000BE8C
	private void InitCallback()
	{
		if (FB.IsInitialized)
		{
			this.Logger.DebugLog("SDK correctly initializated: " + FB.FacebookImpl.SDKUserAgent);
			FB.ActivateApp();
			return;
		}
		this.Logger.DebugErrorLog("Failed to Initialize the Facebook SDK");
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x0000DCCA File Offset: 0x0000BECA
	private void OnHideUnity(bool isGameShown)
	{
		if (!isGameShown)
		{
			Time.timeScale = 0f;
			return;
		}
		Time.timeScale = 1f;
	}

	// Token: 0x04000188 RID: 392
	public FBWindowsLogsManager Logger;
}
