using System;
using UnityEngine;

// Token: 0x020000D6 RID: 214
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Leave Queue")]
public class CTALeaveQueueCore : ClientTriggerActionCore
{
	// Token: 0x06000398 RID: 920 RVA: 0x0001346F File Offset: 0x0001166F
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestLeaveQueue());
	}

	// Token: 0x040002F8 RID: 760
	public int queueID;
}
