using System;
using UnityEngine;

// Token: 0x02000105 RID: 261
[AddComponentMenu("Interactivity/Requirements/IA Match State Required")]
public class IAMatchStateRequired : InteractionRequirement
{
	// Token: 0x06000455 RID: 1109 RVA: 0x00015973 File Offset: 0x00013B73
	public void Start()
	{
		Game.Instance.MatchStateUpdated += this.OnMatchStateUpdated;
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x0001598B File Offset: 0x00013B8B
	public void OnDestroy()
	{
		if (Game.Instance != null)
		{
			Game.Instance.MatchStateUpdated -= this.OnMatchStateUpdated;
		}
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x000159B0 File Offset: 0x00013BB0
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

	// Token: 0x06000458 RID: 1112 RVA: 0x00015A5F File Offset: 0x00013C5F
	private void OnMatchStateUpdated()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0400035D RID: 861
	public MatchState MatchState;

	// Token: 0x0400035E RID: 862
	public ComparisonType Comparison;
}
