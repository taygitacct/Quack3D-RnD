using System;
using UnityEngine;

// Token: 0x020000C0 RID: 192
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Trigger Machine")]
public class CTATriggerMachine : ClientTriggerAction
{
	// Token: 0x06000368 RID: 872 RVA: 0x00012B45 File Offset: 0x00010D45
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestMachineTrigger(this.Machine.ID, false));
	}

	// Token: 0x040002CA RID: 714
	public BaseMachine Machine;
}
