using System;
using UnityEngine;

// Token: 0x020000DE RID: 222
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Set Bit Flag")]
public class CTASetBitFlagCore : ClientTriggerActionCore
{
	// Token: 0x060003AD RID: 941 RVA: 0x000137CB File Offset: 0x000119CB
	protected override void OnExecute()
	{
		Game.Instance.SendBitFlagUpdateRequest(this.BitFlagName, this.BitFlagIndex, true);
	}

	// Token: 0x04000309 RID: 777
	public string BitFlagName;

	// Token: 0x0400030A RID: 778
	public byte BitFlagIndex;
}
