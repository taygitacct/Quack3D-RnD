using System;

// Token: 0x02000091 RID: 145
public class IAWarProgressRequiredCore : IARequiredCore
{
	// Token: 0x060002F8 RID: 760 RVA: 0x00011BC8 File Offset: 0x0000FDC8
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (!Wars.HasKey(this.WarID))
		{
			return false;
		}
		if (this.Comparison == ComparisonType.GreaterThan)
		{
			return Wars.Get(this.WarID).ProgressPercent > this.WarProgress;
		}
		if (this.Comparison == ComparisonType.GreaterThanOrEqual)
		{
			return Wars.Get(this.WarID).ProgressPercent >= this.WarProgress;
		}
		if (this.Comparison == ComparisonType.Equal)
		{
			return Wars.Get(this.WarID).ProgressPercent == this.WarProgress;
		}
		if (this.Comparison == ComparisonType.LessThanOrEqual)
		{
			return Wars.Get(this.WarID).ProgressPercent <= this.WarProgress;
		}
		return this.Comparison == ComparisonType.LessThan && Wars.Get(this.WarID).ProgressPercent < this.WarProgress;
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00011C94 File Offset: 0x0000FE94
	public IAWarProgressRequiredCore()
	{
		Wars.WarsUpdated += base.OnRequirementUpdate;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00011CB0 File Offset: 0x0000FEB0
	~IAWarProgressRequiredCore()
	{
		Wars.WarsUpdated -= base.OnRequirementUpdate;
	}

	// Token: 0x04000261 RID: 609
	public int WarID;

	// Token: 0x04000262 RID: 610
	public float WarProgress;

	// Token: 0x04000263 RID: 611
	public ComparisonType Comparison;
}
