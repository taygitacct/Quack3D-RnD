using System;
using System.Collections.Generic;
using StatCurves;

// Token: 0x0200031C RID: 796
public class Merge : ShopItem
{
	// Token: 0x17000370 RID: 880
	// (get) Token: 0x06001A50 RID: 6736 RVA: 0x000A74CC File Offset: 0x000A56CC
	// (set) Token: 0x06001A51 RID: 6737 RVA: 0x000A74D4 File Offset: 0x000A56D4
	public DateTime? TSComplete { get; set; }

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x06001A52 RID: 6738 RVA: 0x000A74E0 File Offset: 0x000A56E0
	public override int DisplayLevel
	{
		get
		{
			if (this.InvLevel > 0)
			{
				return this.InvLevel;
			}
			if (!ItemTypes.IsScaling(this.Type))
			{
				return this.Level;
			}
			if (this.ScaleMapOverride > 0)
			{
				if (!this.IsScaling)
				{
					return this.Level;
				}
				return Entities.Instance.me.GetRelativeLevel(Levels.GetScaledLevel(this.Level, this.MapLevel, this.MapMaxLevel), this.Level);
			}
			else
			{
				if (!Game.Instance.AreaData.DoRewardsScale)
				{
					return this.Level;
				}
				return Entities.Instance.me.GetRelativeLevel(Entities.Instance.me.ScaledLevel, this.Level);
			}
		}
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x06001A53 RID: 6739 RVA: 0x000A7592 File Offset: 0x000A5792
	public override float DisplayMaxHealth
	{
		get
		{
			if (!this.IsCosmetic)
			{
				return GameCurves.GetRealItemStatValue(Stat.MaxHealth, this.MaxHealthControl, base.EquipSlot, (float)this.DisplayLevel + base.RarityLevelDiff + (float)this.DisplayPowerOffset / 20f);
			}
			return 0f;
		}
	}

	// Token: 0x17000373 RID: 883
	// (get) Token: 0x06001A54 RID: 6740 RVA: 0x000A75D0 File Offset: 0x000A57D0
	public override float DisplayAttack
	{
		get
		{
			if (!this.IsCosmetic)
			{
				return GameCurves.GetRealItemStatValue(Stat.Attack, this.AttackControl, base.EquipSlot, (float)this.DisplayLevel + base.RarityLevelDiff + (float)this.DisplayPowerOffset / 20f);
			}
			return 0f;
		}
	}

	// Token: 0x17000374 RID: 884
	// (get) Token: 0x06001A55 RID: 6741 RVA: 0x000A760E File Offset: 0x000A580E
	public override float DisplayArmor
	{
		get
		{
			if (!this.IsCosmetic)
			{
				return GameCurves.GetRealItemStatValue(Stat.Armor, this.ArmorControl, base.EquipSlot, (float)this.DisplayLevel + base.RarityLevelDiff + (float)this.DisplayPowerOffset / 20f);
			}
			return 0f;
		}
	}

	// Token: 0x17000375 RID: 885
	// (get) Token: 0x06001A56 RID: 6742 RVA: 0x000A764C File Offset: 0x000A584C
	public override float DisplayEvasion
	{
		get
		{
			if (!this.IsCosmetic)
			{
				return GameCurves.GetRealItemStatValue(Stat.Evasion, this.EvasionControl, base.EquipSlot, (float)this.DisplayLevel + base.RarityLevelDiff + (float)this.DisplayPowerOffset / 20f);
			}
			return 0f;
		}
	}

	// Token: 0x17000376 RID: 886
	// (get) Token: 0x06001A57 RID: 6743 RVA: 0x000A768A File Offset: 0x000A588A
	public override float DisplayCrit
	{
		get
		{
			if (!this.IsCosmetic)
			{
				return GameCurves.GetRealItemStatValue(Stat.Crit, this.CritControl, base.EquipSlot, (float)this.DisplayLevel + base.RarityLevelDiff + (float)this.DisplayPowerOffset / 20f);
			}
			return 0f;
		}
	}

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x06001A58 RID: 6744 RVA: 0x000A76C8 File Offset: 0x000A58C8
	public override float DisplayHaste
	{
		get
		{
			if (!this.IsCosmetic)
			{
				return GameCurves.GetRealItemStatValue(Stat.Haste, this.HasteControl, base.EquipSlot, (float)this.DisplayLevel + base.RarityLevelDiff + (float)this.DisplayPowerOffset / 20f);
			}
			return 0f;
		}
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x000A771A File Offset: 0x000A591A
	public override string GetDescription()
	{
		return base.GetDescription();
	}

	// Token: 0x040013CE RID: 5070
	public int MergeID;

	// Token: 0x040013CF RID: 5071
	public int ItemID;

	// Token: 0x040013D0 RID: 5072
	public float MergeMinutes;

	// Token: 0x040013D1 RID: 5073
	public int MergeCost;

	// Token: 0x040013D2 RID: 5074
	public bool IsCraftOnly;

	// Token: 0x040013D3 RID: 5075
	public bool IsSpeedUpDisabled;

	// Token: 0x040013D4 RID: 5076
	public int InvLevel;

	// Token: 0x040013D6 RID: 5078
	public List<MergeItem> MergeItems = new List<MergeItem>();
}
