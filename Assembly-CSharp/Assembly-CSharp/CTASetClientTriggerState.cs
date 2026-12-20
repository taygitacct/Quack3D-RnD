using System;
using UnityEngine;

// Token: 0x020000B8 RID: 184
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Set Client Trigger State")]
public class CTASetClientTriggerState : ClientTriggerAction
{
	// Token: 0x06000351 RID: 849 RVA: 0x0001289A File Offset: 0x00010A9A
	protected override void OnExecute()
	{
		this.ClientTrigger.SetState(this.State, Entities.Instance.me.ID);
	}

	// Token: 0x040002A6 RID: 678
	public ClientTrigger ClientTrigger;

	// Token: 0x040002A7 RID: 679
	public byte State;
}
