using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200011E RID: 286
[AddComponentMenu("Interactivity/Requirements/IA Trade Skill Level Required")]
public class IATradeSkillLevelRequired : InteractionRequirement
{
	// Token: 0x060004C2 RID: 1218 RVA: 0x000169B8 File Offset: 0x00014BB8
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		switch (this.comparison)
		{
		case ComparisonType.GreaterThanOrEqual:
			return Entities.Instance.me.tradeSkillLevel[this.tradeSkillType] >= this.level;
		case ComparisonType.GreaterThan:
			return Entities.Instance.me.tradeSkillLevel[this.tradeSkillType] > this.level;
		case ComparisonType.Equal:
			return Entities.Instance.me.tradeSkillLevel[this.tradeSkillType] == this.level;
		case ComparisonType.LessThan:
			return Entities.Instance.me.tradeSkillLevel[this.tradeSkillType] < this.level;
		case ComparisonType.LessThanOrEqual:
			return Entities.Instance.me.tradeSkillLevel[this.tradeSkillType] <= this.level;
		default:
			return false;
		}
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00016AA1 File Offset: 0x00014CA1
	private void OnTradeSkillLevelUpdated(TradeSkillType type, int level)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x00016AA9 File Offset: 0x00014CA9
	public void OnEnable()
	{
		Entities.Instance.me.TradeSkillLevelUpdated += this.OnTradeSkillLevelUpdated;
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x00016AC6 File Offset: 0x00014CC6
	public void OnDisable()
	{
		if (Entities.Instance != null && Entities.Instance.me != null)
		{
			Entities.Instance.me.TradeSkillLevelUpdated -= this.OnTradeSkillLevelUpdated;
		}
	}

	// Token: 0x04000397 RID: 919
	public int level;

	// Token: 0x04000398 RID: 920
	public TradeSkillType tradeSkillType;

	// Token: 0x04000399 RID: 921
	public ComparisonType comparison;
}
