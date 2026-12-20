using System;
using Assets.Scripts.Game;

// Token: 0x0200034F RID: 847
public class SpellEffect
{
	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x000B2FB8 File Offset: 0x000B11B8
	public EffectTemplate effectT
	{
		get
		{
			return EffectTemplates.Get(this.effectID, this.upgradeID, 0);
		}
	}

	// Token: 0x04001600 RID: 5632
	public int effectID;

	// Token: 0x04001601 RID: 5633
	public int upgradeID;

	// Token: 0x04001602 RID: 5634
	public bool hideDesc;
}
