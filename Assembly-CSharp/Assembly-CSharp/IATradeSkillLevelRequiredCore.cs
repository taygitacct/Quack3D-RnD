using System;
using StatCurves;

// Token: 0x0200008E RID: 142
public class IATradeSkillLevelRequiredCore : IARequiredCore
{
	// Token: 0x060002F1 RID: 753 RVA: 0x00011A34 File Offset: 0x0000FC34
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

	// Token: 0x060002F2 RID: 754 RVA: 0x00011B1D File Offset: 0x0000FD1D
	public IATradeSkillLevelRequiredCore()
	{
		Entities.Instance.me.TradeSkillLevelUpdated += this.CheckRequirement;
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00011B40 File Offset: 0x0000FD40
	private void CheckRequirement(TradeSkillType type, int level)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00011B48 File Offset: 0x0000FD48
	~IATradeSkillLevelRequiredCore()
	{
		Entities.Instance.me.TradeSkillLevelUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000259 RID: 601
	public int level;

	// Token: 0x0400025A RID: 602
	public TradeSkillType tradeSkillType;

	// Token: 0x0400025B RID: 603
	public ComparisonType comparison;
}
