using System;
using UnityEngine;

// Token: 0x020000A1 RID: 161
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Enter Queue")]
public class CTAEnterQueue : ClientTriggerAction
{
	// Token: 0x0600031D RID: 797 RVA: 0x00012075 File Offset: 0x00010275
	protected override void OnExecute()
	{
		AEC.getInstance().sendRequest(new RequestJoinQueue(this.queueID, "", false));
	}

	// Token: 0x0400027D RID: 637
	public int queueID;
}
