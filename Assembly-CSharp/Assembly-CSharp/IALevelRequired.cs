using System;
using UnityEngine;

// Token: 0x02000101 RID: 257
[AddComponentMenu("Interactivity/Requirements/IA Level Required")]
public class IALevelRequired : InteractionRequirement
{
	// Token: 0x06000443 RID: 1091 RVA: 0x0001560C File Offset: 0x0001380C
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

	// Token: 0x06000444 RID: 1092 RVA: 0x000156C4 File Offset: 0x000138C4
	public void OnEnable()
	{
		Entities.Instance.me.LevelUpdated += this.OnLevelUpdated;
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x000156E1 File Offset: 0x000138E1
	private void OnLevelUpdated()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x000156E9 File Offset: 0x000138E9
	public void OnDisable()
	{
		if (Entities.Instance != null && Entities.Instance.me != null)
		{
			Entities.Instance.me.LevelUpdated -= this.OnLevelUpdated;
		}
	}

	// Token: 0x04000353 RID: 851
	public int Level;

	// Token: 0x04000354 RID: 852
	public ComparisonType Comparison;
}
