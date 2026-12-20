using System;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000053 RID: 83
public class FBWindowsVirtualGamepadManager : MonoBehaviour
{
	// Token: 0x0600022C RID: 556 RVA: 0x0000F133 File Offset: 0x0000D333
	public void SetVirtualGamepadLayout()
	{
		this.Logger.DebugLog("Setting Virtual Gamepad Layout to " + this.NewVirtualGamepadLayout.text);
		FB.Windows.SetVirtualGamepadLayout(this.NewVirtualGamepadLayout.text, new FacebookDelegate<IVirtualGamepadLayoutResult>(this.CallbackSetVirtualGamepadLayout));
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0000F174 File Offset: 0x0000D374
	private void CallbackSetVirtualGamepadLayout(IVirtualGamepadLayoutResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog("Error setting Virtual Gamepad Layout: " + result.RawResult);
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Virtual Gamepad Layout set: " + result.Success);
	}

	// Token: 0x040001AB RID: 427
	public FBWindowsLogsManager Logger;

	// Token: 0x040001AC RID: 428
	public InputField NewVirtualGamepadLayout;
}
