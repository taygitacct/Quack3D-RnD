using System;
using UnityEngine;

// Token: 0x020000A8 RID: 168
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Infusion")]
public class CTAInfusion : ClientTriggerAction
{
	// Token: 0x0600032B RID: 811 RVA: 0x00012119 File Offset: 0x00010319
	protected override void OnExecute()
	{
		UIInfusion.Load();
	}

	// Token: 0x04000284 RID: 644
	public int ID;
}
