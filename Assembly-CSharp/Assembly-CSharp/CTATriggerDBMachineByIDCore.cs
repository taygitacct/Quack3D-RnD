using System;
using UnityEngine;

// Token: 0x020000E2 RID: 226
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Trigger DB Machine")]
public class CTATriggerDBMachineByIDCore : ClientTriggerActionCore
{
	// Token: 0x060003B8 RID: 952 RVA: 0x000138E2 File Offset: 0x00011AE2
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestMachineTrigger(this.MachineID, true));
		UIWindow.ClearWindows();
	}

	// Token: 0x04000314 RID: 788
	public int MachineID;
}
