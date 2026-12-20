using System;
using UnityEngine;

// Token: 0x020000AE RID: 174
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Open Apop")]
public class CTAOpenApop : ClientTriggerAction
{
	// Token: 0x0600033C RID: 828 RVA: 0x000123B0 File Offset: 0x000105B0
	protected override void OnExecute()
	{
		ApopViewer.Show(this.ApopID);
	}

	// Token: 0x04000295 RID: 661
	public int ApopID;
}
