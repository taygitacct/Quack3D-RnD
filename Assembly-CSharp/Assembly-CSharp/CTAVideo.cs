using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000C4 RID: 196
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Video")]
public class CTAVideo : ClientTriggerAction
{
	// Token: 0x06000370 RID: 880 RVA: 0x00012BFE File Offset: 0x00010DFE
	protected override void OnExecute()
	{
	}

	// Token: 0x06000371 RID: 881 RVA: 0x00012C00 File Offset: 0x00010E00
	private void OnComplete()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.OnCompleteActions)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x040002E5 RID: 741
	public string URL_Youtube;

	// Token: 0x040002E6 RID: 742
	public string URL;

	// Token: 0x040002E7 RID: 743
	public List<ClientTriggerAction> OnCompleteActions;
}
