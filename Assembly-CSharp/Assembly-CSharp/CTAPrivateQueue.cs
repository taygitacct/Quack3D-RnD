using System;
using UnityEngine;

// Token: 0x020000B3 RID: 179
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Private Queue")]
public class CTAPrivateQueue : ClientTriggerAction
{
	// Token: 0x06000346 RID: 838 RVA: 0x000126E6 File Offset: 0x000108E6
	protected override void OnExecute()
	{
		PrivateQueueUI.Show(this.queueID);
	}

	// Token: 0x0400029D RID: 669
	public int queueID;
}
