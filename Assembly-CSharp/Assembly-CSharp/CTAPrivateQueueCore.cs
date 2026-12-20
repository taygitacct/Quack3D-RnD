using System;
using UnityEngine;

// Token: 0x020000DB RID: 219
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Private Queue")]
public class CTAPrivateQueueCore : ClientTriggerActionCore
{
	// Token: 0x060003A6 RID: 934 RVA: 0x0001367B File Offset: 0x0001187B
	protected override void OnExecute()
	{
		PrivateQueueUI.Show(this.queueID);
	}

	// Token: 0x04000304 RID: 772
	public int queueID;
}
