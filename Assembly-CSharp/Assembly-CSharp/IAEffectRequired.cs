using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020000FD RID: 253
[AddComponentMenu("Interactivity/Requirements/IA Effect Required")]
public class IAEffectRequired : InteractionRequirement
{
	// Token: 0x06000431 RID: 1073 RVA: 0x000152A4 File Offset: 0x000134A4
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = (from x in Entities.Instance.me.effects
		where this.EffectIDs.Contains(x.template.ID)
		select x).FirstOrDefault<Effect>() != null;
		if (this.Not)
		{
			flag = !flag;
		}
		return flag;
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x000152E8 File Offset: 0x000134E8
	private void OnEnable()
	{
		Entities.Instance.me.EffectAdded += this.OnEffectAddedOrRemoved;
		Entities.Instance.me.EffectRemoved += this.OnEffectAddedOrRemoved;
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x00015320 File Offset: 0x00013520
	private void OnEffectAddedOrRemoved(Effect effect)
	{
		if (this.EffectIDs.Contains(effect.template.ID))
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x00015340 File Offset: 0x00013540
	private void OnDisable()
	{
		Entities.Instance.me.EffectAdded -= this.OnEffectAddedOrRemoved;
		Entities.Instance.me.EffectRemoved -= this.OnEffectAddedOrRemoved;
	}

	// Token: 0x0400034A RID: 842
	public List<int> EffectIDs = new List<int>();

	// Token: 0x0400034B RID: 843
	public bool Not;
}
