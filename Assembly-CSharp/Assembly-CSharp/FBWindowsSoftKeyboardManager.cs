using System;
using Facebook.Unity;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class FBWindowsSoftKeyboardManager : MonoBehaviour
{
	// Token: 0x0600021D RID: 541 RVA: 0x0000EDBD File Offset: 0x0000CFBD
	public void SetSoftKeyboardOpenButton()
	{
		this.Logger.DebugLog("Setting Soft Keyboard Open");
		FB.Windows.SetSoftKeyboardOpen(true, new FacebookDelegate<ISoftKeyboardOpenResult>(this.CallbackSetSoftKeyboardOpen));
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000EDE4 File Offset: 0x0000CFE4
	private void CallbackSetSoftKeyboardOpen(ISoftKeyboardOpenResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog("Error setting Soft Keyboard Open: " + result.RawResult);
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Soft Keyboard Open set: " + result.Success);
	}

	// Token: 0x040001A1 RID: 417
	public FBWindowsLogsManager Logger;
}
