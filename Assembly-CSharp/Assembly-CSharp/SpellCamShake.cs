using System;

// Token: 0x0200034B RID: 843
public class SpellCamShake
{
	// Token: 0x06001CBF RID: 7359 RVA: 0x000B2EFC File Offset: 0x000B10FC
	public float GetImpactMultiplier(CombatSolver.SpellResult spellResult, bool isAA)
	{
		if (spellResult == CombatSolver.SpellResult.Miss || spellResult == CombatSolver.SpellResult.Dodge)
		{
			return 0f;
		}
		float num = this.multiplier;
		if (isAA)
		{
			num /= 3f;
		}
		if (spellResult == CombatSolver.SpellResult.Crit)
		{
			num *= 2f;
		}
		return num;
	}

	// Token: 0x040015DA RID: 5594
	public SpellCamShake.Target target = SpellCamShake.Target.Caster;

	// Token: 0x040015DB RID: 5595
	public float multiplier = 1f;

	// Token: 0x040015DC RID: 5596
	public SpellCamShake.Trigger trigger = SpellCamShake.Trigger.Impact;

	// Token: 0x040015DD RID: 5597
	public SpellCamShake.Style style = SpellCamShake.Style.Random;

	// Token: 0x02000B1D RID: 2845
	public enum Target
	{
		// Token: 0x040044A3 RID: 17571
		None,
		// Token: 0x040044A4 RID: 17572
		Caster,
		// Token: 0x040044A5 RID: 17573
		Target,
		// Token: 0x040044A6 RID: 17574
		All
	}

	// Token: 0x02000B1E RID: 2846
	public enum Style
	{
		// Token: 0x040044A8 RID: 17576
		None,
		// Token: 0x040044A9 RID: 17577
		Random,
		// Token: 0x040044AA RID: 17578
		WeaponFollow,
		// Token: 0x040044AB RID: 17579
		Jitter,
		// Token: 0x040044AC RID: 17580
		Rotate
	}

	// Token: 0x02000B1F RID: 2847
	public enum Trigger
	{
		// Token: 0x040044AE RID: 17582
		None,
		// Token: 0x040044AF RID: 17583
		Impact,
		// Token: 0x040044B0 RID: 17584
		Cast
	}
}
