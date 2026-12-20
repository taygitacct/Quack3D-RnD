using System;
using UnityEngine;

// Token: 0x020000BF RID: 191
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Trigger Client Trigger")]
public class CTATriggerClientTrigger : ClientTriggerAction
{
	// Token: 0x06000366 RID: 870 RVA: 0x00012B2A File Offset: 0x00010D2A
	protected override void OnExecute()
	{
		this.clientTrigger.Trigger(this.checkRequirements);
	}

	// Token: 0x040002C8 RID: 712
	public ClientTrigger clientTrigger;

	// Token: 0x040002C9 RID: 713
	public bool checkRequirements;
}
