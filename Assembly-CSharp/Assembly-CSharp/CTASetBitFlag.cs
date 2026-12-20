using System;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Set Bit Flag")]
public class CTASetBitFlag : ClientTriggerAction
{
	// Token: 0x0600034F RID: 847 RVA: 0x00012879 File Offset: 0x00010A79
	protected override void OnExecute()
	{
		Game.Instance.SendBitFlagUpdateRequest(this.BitFlagName, this.BitFlagIndex, true);
	}

	// Token: 0x040002A4 RID: 676
	public string BitFlagName;

	// Token: 0x040002A5 RID: 677
	public byte BitFlagIndex;
}
