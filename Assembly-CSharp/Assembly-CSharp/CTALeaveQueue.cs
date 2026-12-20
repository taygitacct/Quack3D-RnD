using System;
using UnityEngine;

// Token: 0x020000A9 RID: 169
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Leave Queue")]
public class CTALeaveQueue : ClientTriggerAction
{
	// Token: 0x0600032D RID: 813 RVA: 0x00012128 File Offset: 0x00010328
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestLeaveQueue());
	}

	// Token: 0x04000285 RID: 645
	public int queueID;
}
