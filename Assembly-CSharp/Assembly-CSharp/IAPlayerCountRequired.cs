using System;
using UnityEngine;

// Token: 0x02000111 RID: 273
[AddComponentMenu("Interactivity/Requirements/IA Player Count Required")]
public class IAPlayerCountRequired : InteractionRequirement
{
	// Token: 0x0600048D RID: 1165 RVA: 0x000162A8 File Offset: 0x000144A8
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		int playerCountByCellId = Entities.Instance.GetPlayerCountByCellId(Game.Instance.CurrentCell.CellID);
		switch (this.Comparison)
		{
		case ComparisonType.GreaterThanOrEqual:
			if (playerCountByCellId >= this.TargetCount)
			{
				return true;
			}
			break;
		case ComparisonType.GreaterThan:
			if (playerCountByCellId > this.TargetCount)
			{
				return true;
			}
			break;
		case ComparisonType.Equal:
			if (playerCountByCellId == this.TargetCount)
			{
				return true;
			}
			break;
		case ComparisonType.LessThan:
			if (playerCountByCellId < this.TargetCount)
			{
				return true;
			}
			break;
		case ComparisonType.LessThanOrEqual:
			if (playerCountByCellId <= this.TargetCount)
			{
				return true;
			}
			break;
		default:
			return false;
		}
		return false;
	}

	// Token: 0x0400037C RID: 892
	public int TargetCount;

	// Token: 0x0400037D RID: 893
	public ComparisonType Comparison;
}
