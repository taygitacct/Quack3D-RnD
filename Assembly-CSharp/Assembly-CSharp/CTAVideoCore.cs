using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E4 RID: 228
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Video")]
public class CTAVideoCore : ClientTriggerActionCore
{
	// Token: 0x060003BC RID: 956 RVA: 0x0001392C File Offset: 0x00011B2C
	protected override void OnExecute()
	{
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00013930 File Offset: 0x00011B30
	private void OnComplete()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.OnCompleteActions)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x04000316 RID: 790
	public string URL_Youtube;

	// Token: 0x04000317 RID: 791
	public string URL;

	// Token: 0x04000318 RID: 792
	public List<ClientTriggerAction> OnCompleteActions;
}
