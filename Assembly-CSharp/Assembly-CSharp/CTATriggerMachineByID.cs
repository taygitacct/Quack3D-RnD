using System;
using UnityEngine;

// Token: 0x020000C1 RID: 193
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Trigger Machine")]
public class CTATriggerMachineByID : ClientTriggerAction
{
	// Token: 0x0600036A RID: 874 RVA: 0x00012B6A File Offset: 0x00010D6A
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestMachineTrigger(this.machineID, false));
		UIWindow.ClearWindows();
	}

	// Token: 0x040002CB RID: 715
	public int machineID;
}
