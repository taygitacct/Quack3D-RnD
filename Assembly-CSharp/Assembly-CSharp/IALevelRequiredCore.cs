using System;

// Token: 0x02000076 RID: 118
public class IALevelRequiredCore : IARequiredCore
{
	// Token: 0x060002AA RID: 682 RVA: 0x00010DE8 File Offset: 0x0000EFE8
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.Comparison == ComparisonType.GreaterThan)
		{
			return Entities.Instance.me.Level > this.Level;
		}
		if (this.Comparison == ComparisonType.GreaterThanOrEqual)
		{
			return Entities.Instance.me.Level >= this.Level;
		}
		if (this.Comparison == ComparisonType.Equal)
		{
			return Entities.Instance.me.Level == this.Level;
		}
		if (this.Comparison == ComparisonType.LessThanOrEqual)
		{
			return Entities.Instance.me.Level <= this.Level;
		}
		return this.Comparison == ComparisonType.LessThan && Entities.Instance.me.Level < this.Level;
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00010EA0 File Offset: 0x0000F0A0
	public IALevelRequiredCore()
	{
		Entities.Instance.me.LevelUpdated += this.CheckRequirement;
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00010EC3 File Offset: 0x0000F0C3
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00010ECC File Offset: 0x0000F0CC
	~IALevelRequiredCore()
	{
		Entities.Instance.me.LevelUpdated -= this.CheckRequirement;
	}

	// Token: 0x0400021D RID: 541
	public int Level;

	// Token: 0x0400021E RID: 542
	public ComparisonType Comparison;
}
