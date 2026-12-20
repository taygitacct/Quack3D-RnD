using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000198 RID: 408
[AddComponentMenu("Interactivity/Machines/Machine")]
public class Machine : BaseMachine
{
	// Token: 0x060006AA RID: 1706 RVA: 0x00020FF5 File Offset: 0x0001F1F5
	public override void Trigger(bool checkRequirements)
	{
		AEC.getInstance().sendRequest(new RequestMachineTrigger(this.ID, false));
	}

	// Token: 0x04000576 RID: 1398
	public bool IsAutoTrigger;

	// Token: 0x04000577 RID: 1399
	public List<ListenerAction> Actions = new List<ListenerAction>();

	// Token: 0x04000578 RID: 1400
	public AreaEvent AreaEvent;
}
