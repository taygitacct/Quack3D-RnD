using System;
using UnityEngine;

// Token: 0x020000D0 RID: 208
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Enter Queue")]
public class CTAEnterQueueCore : ClientTriggerActionCore
{
	// Token: 0x0600038C RID: 908 RVA: 0x000133F2 File Offset: 0x000115F2
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestJoinQueue(this.queueID, "", false));
	}

	// Token: 0x040002F4 RID: 756
	public int queueID;
}
