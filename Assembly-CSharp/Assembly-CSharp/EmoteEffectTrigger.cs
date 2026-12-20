using System;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class EmoteEffectTrigger : EffectTrigger
{
	// Token: 0x0600113C RID: 4412 RVA: 0x00064BBA File Offset: 0x00062DBA
	public void PlayEmoteEffect(AnimationEvent ae)
	{
		base.PlayEffect(ae);
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x00064BC3 File Offset: 0x00062DC3
	public void PauseEmoteEffect(AnimationEvent ae)
	{
		base.PauseEffect(ae);
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x00064BCC File Offset: 0x00062DCC
	public void UnpauseEmoteEffect(AnimationEvent ae)
	{
		base.UnpauseEffect(ae);
	}

	// Token: 0x0600113F RID: 4415 RVA: 0x00064BD5 File Offset: 0x00062DD5
	public void StopEmoteEffect(AnimationEvent ae)
	{
		base.StopEffect(ae);
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x00064BDE File Offset: 0x00062DDE
	public void EnableEmoteObject(AnimationEvent ae)
	{
		base.EnableObject(ae);
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x00064BE7 File Offset: 0x00062DE7
	public void DisableEmoteObject(AnimationEvent ae)
	{
		base.DisableObject(ae);
	}
}
