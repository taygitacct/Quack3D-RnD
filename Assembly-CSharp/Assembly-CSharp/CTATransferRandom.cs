using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000BE RID: 190
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Transfer Random")]
public class CTATransferRandom : ClientTriggerAction
{
	// Token: 0x06000364 RID: 868 RVA: 0x00012AE0 File Offset: 0x00010CE0
	protected override void OnExecute()
	{
		int id = this.MapIDs[UnityEngine.Random.Range(0, this.MapIDs.Count)];
		Game.Instance.SendAreaJoinRequest(id, false, false);
	}

	// Token: 0x040002C7 RID: 711
	public List<int> MapIDs = new List<int>();
}
