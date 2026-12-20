using System;
using System.Linq;
using StatCurves;

// Token: 0x02000333 RID: 819
public class QuestRewardItem : Item
{
	// Token: 0x06001C0D RID: 7181 RVA: 0x000AFB46 File Offset: 0x000ADD46
	public bool IsFallbackReward()
	{
		return this.ClassIDs != null && this.ClassIDs.Contains(-1);
	}

	// Token: 0x06001C0E RID: 7182 RVA: 0x000AFB61 File Offset: 0x000ADD61
	public bool CanClaim()
	{
		return this.ClassIDs == null || this.ClassIDs.Contains(Session.MyPlayerData.EquippedClassID);
	}

	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06001C0F RID: 7183 RVA: 0x000AFB88 File Offset: 0x000ADD88
	public override int DisplayLevel
	{
		get
		{
			if (this.IsScaling)
			{
				return Entities.Instance.me.GetRelativeLevel(Levels.GetScaledLevel(Entities.Instance.me.Level, this.MapLevel, this.MapMaxLevel), this.Level);
			}
			return this.Level;
		}
	}

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x06001C10 RID: 7184 RVA: 0x000AFBD9 File Offset: 0x000ADDD9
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

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x06001C11 RID: 7185 RVA: 0x000AFC17 File Offset: 0x000ADE17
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

	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x06001C12 RID: 7186 RVA: 0x000AFC55 File Offset: 0x000ADE55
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

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06001C13 RID: 7187 RVA: 0x000AFC93 File Offset: 0x000ADE93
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

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06001C14 RID: 7188 RVA: 0x000AFCD1 File Offset: 0x000ADED1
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

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06001C15 RID: 7189 RVA: 0x000AFD0F File Offset: 0x000ADF0F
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

	// Token: 0x04001533 RID: 5427
	public float Rate;

	// Token: 0x04001534 RID: 5428
	public byte RewardType;

	// Token: 0x04001535 RID: 5429
	public bool IsScaling;

	// Token: 0x04001536 RID: 5430
	public int MapLevel;

	// Token: 0x04001537 RID: 5431
	public int MapMaxLevel;

	// Token: 0x04001538 RID: 5432
	public int[] ClassIDs;
}
