using System;
using UnityEngine;

// Token: 0x020000E3 RID: 227
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Trigger Machine")]
public class CTATriggerMachineByIDCore : ClientTriggerActionCore
{
	// Token: 0x060003BA RID: 954 RVA: 0x00013907 File Offset: 0x00011B07
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestMachineTrigger(this.machineID, false));
		UIWindow.ClearWindows();
	}

	// Token: 0x04000315 RID: 789
	public int machineID;
}
