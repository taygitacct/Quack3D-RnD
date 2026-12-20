using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E1 RID: 225
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Transfer Random")]
public class CTATransferRandomCore : ClientTriggerActionCore
{
	// Token: 0x060003B6 RID: 950 RVA: 0x00013898 File Offset: 0x00011A98
	protected override void OnExecute()
	{
		int id = this.MapIDs[UnityEngine.Random.Range(0, this.MapIDs.Count)];
		Game.Instance.SendAreaJoinRequest(id, false, false);
	}

	// Token: 0x04000313 RID: 787
	public List<int> MapIDs = new List<int>();
}
