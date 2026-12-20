using System;

// Token: 0x02000079 RID: 121
internal class IAMatchStateRequiredCore : IARequiredCore
{
	// Token: 0x060002B5 RID: 693 RVA: 0x00011018 File Offset: 0x0000F218
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		switch (this.Comparison)
		{
		case ComparisonType.GreaterThanOrEqual:
			return Game.Instance.AreaData.MatchState >= this.MatchState;
		case ComparisonType.GreaterThan:
			return Game.Instance.AreaData.MatchState > this.MatchState;
		case ComparisonType.Equal:
			return Game.Instance.AreaData.MatchState == this.MatchState;
		case ComparisonType.LessThan:
			return Game.Instance.AreaData.MatchState < this.MatchState;
		case ComparisonType.LessThanOrEqual:
			return Game.Instance.AreaData.MatchState <= this.MatchState;
		default:
			return false;
		}
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x000110C7 File Offset: 0x0000F2C7
	private void OnMatchStateUpdated()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x04000225 RID: 549
	public MatchState MatchState;

	// Token: 0x04000226 RID: 550
	public ComparisonType Comparison;
}
