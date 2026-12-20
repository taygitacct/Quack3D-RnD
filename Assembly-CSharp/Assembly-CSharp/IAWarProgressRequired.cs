using System;
using UnityEngine;

// Token: 0x02000121 RID: 289
[AddComponentMenu("Interactivity/Requirements/IA War Progress Required")]
public class IAWarProgressRequired : InteractionRequirement
{
	// Token: 0x060004CE RID: 1230 RVA: 0x00016BF8 File Offset: 0x00014DF8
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

	// Token: 0x060004CF RID: 1231 RVA: 0x00016CC4 File Offset: 0x00014EC4
	public void OnEnable()
	{
		Wars.WarsUpdated += base.OnRequirementUpdate;
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x00016CD7 File Offset: 0x00014ED7
	public void OnDisable()
	{
		Wars.WarsUpdated -= base.OnRequirementUpdate;
	}

	// Token: 0x0400039E RID: 926
	public int WarID;

	// Token: 0x0400039F RID: 927
	public float WarProgress;

	// Token: 0x040003A0 RID: 928
	public ComparisonType Comparison;
}
