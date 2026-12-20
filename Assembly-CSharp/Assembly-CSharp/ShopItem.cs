using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000346 RID: 838
public class ShopItem : Item
{
	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06001C78 RID: 7288 RVA: 0x000B1A74 File Offset: 0x000AFC74
	public override int DisplayLevel
	{
		get
		{
			if (!this.IsScaling)
			{
				return this.Level;
			}
			return Entities.Instance.me.GetRelativeLevel(Levels.GetScaledLevel(Entities.Instance.me.Level, this.MapLevel, this.MapMaxLevel), this.Level);
		}
	}

	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06001C79 RID: 7289 RVA: 0x000B1AC5 File Offset: 0x000AFCC5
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

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06001C7A RID: 7290 RVA: 0x000B1B03 File Offset: 0x000AFD03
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

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06001C7B RID: 7291 RVA: 0x000B1B41 File Offset: 0x000AFD41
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

	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x06001C7C RID: 7292 RVA: 0x000B1B7F File Offset: 0x000AFD7F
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

	// Token: 0x170003C8 RID: 968
	// (get) Token: 0x06001C7D RID: 7293 RVA: 0x000B1BBD File Offset: 0x000AFDBD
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

	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x06001C7E RID: 7294 RVA: 0x000B1BFB File Offset: 0x000AFDFB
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

	// Token: 0x06001C7F RID: 7295 RVA: 0x000B1C3C File Offset: 0x000AFE3C
	public bool IsAvailable()
	{
		return (!Wars.HasKey(this.WarID) || Wars.Get(this.WarID).ProgressPercent >= this.WarProgress) && Session.MyPlayerData.CheckBitFlag(this.BitFlagName, this.BitFlagIndex) && Session.MyPlayerData.GetQSValue(this.QSIndex) >= this.QSValue && Session.MyPlayerData.GetClassRank(this.ClassID) >= this.ClassRank && Session.MyPlayerData.GloryLevel >= this.GloryLevel;
	}

	// Token: 0x06001C80 RID: 7296 RVA: 0x000B1CD4 File Offset: 0x000AFED4
	public string GetLockInfo()
	{
		if (!string.IsNullOrEmpty(this.RequirementText))
		{
			return this.RequirementText;
		}
		if (Wars.HasKey(this.WarID) && Wars.Get(this.WarID).ProgressPercent < this.WarProgress)
		{
			return ((int)Mathf.Round(this.WarProgress * 100f)).ToString() + "% progress required in " + Wars.Get(this.WarID).Name + " war to unlock this item.";
		}
		if (!Session.MyPlayerData.CheckBitFlag(this.BitFlagName, this.BitFlagIndex))
		{
			return this.RequiredBadgeName + " Badge required to unlock this item.";
		}
		if (Session.MyPlayerData.GetQSValue(this.QSIndex) < this.QSValue)
		{
			return "Quest requirement not met.";
		}
		if (Session.MyPlayerData.GetClassRank(this.ClassID) < this.ClassRank)
		{
			return string.Concat(new string[]
			{
				"Requires Rank ",
				this.ClassRank.ToString(),
				" ",
				CombatClass.GetClassByID(this.ClassID).Name,
				" to unlock this item."
			});
		}
		if (Session.MyPlayerData.GloryLevel < this.GloryLevel)
		{
			return "Requires Glory Level " + this.GloryLevel.ToString() + " to unlock this item.";
		}
		return null;
	}

	// Token: 0x06001C81 RID: 7297 RVA: 0x000B1E26 File Offset: 0x000B0026
	public bool IsVisibleInStore()
	{
		return this.IsAvailable() || !this.HideUnavailable;
	}

	// Token: 0x170003CA RID: 970
	// (get) Token: 0x06001C82 RID: 7298 RVA: 0x000B1E3C File Offset: 0x000B003C
	public virtual string CurrencyString
	{
		get
		{
			if (this.TokenID > 0)
			{
				Item item = Items.Get(this.TokenID);
				if (item != null)
				{
					return item.Name;
				}
				return "";
			}
			else
			{
				if (!this.IsMC)
				{
					return "Gold";
				}
				return "Dragon Crystals";
			}
		}
	}

	// Token: 0x170003CB RID: 971
	// (get) Token: 0x06001C83 RID: 7299 RVA: 0x000B1E81 File Offset: 0x000B0081
	public virtual int CurrencyCost
	{
		get
		{
			if (this.TokenID <= 0)
			{
				return this.Cost;
			}
			return this.TokenQty;
		}
	}

	// Token: 0x170003CC RID: 972
	// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000B1E9C File Offset: 0x000B009C
	public string CurrencyIcon
	{
		get
		{
			if (this.TokenID > 0)
			{
				Item item = Items.Get(this.TokenID);
				if (item != null)
				{
					return item.Icon;
				}
				return "";
			}
			else
			{
				if (!this.IsMC)
				{
					return "Coin";
				}
				return "DragonGem";
			}
		}
	}

	// Token: 0x170003CD RID: 973
	// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000B1EE4 File Offset: 0x000B00E4
	public string CurrencyIconFg
	{
		get
		{
			if (this.TokenID <= 0)
			{
				return "";
			}
			Item item = Items.Get(this.TokenID);
			if (item != null)
			{
				return item.IconFg;
			}
			return "";
		}
	}

	// Token: 0x040015AD RID: 5549
	public int ShopItemID;

	// Token: 0x040015AE RID: 5550
	public bool HideUnavailable;

	// Token: 0x040015AF RID: 5551
	public string BitFlagName;

	// Token: 0x040015B0 RID: 5552
	public byte BitFlagIndex;

	// Token: 0x040015B1 RID: 5553
	public string RequiredBadgeName;

	// Token: 0x040015B2 RID: 5554
	public int QSIndex;

	// Token: 0x040015B3 RID: 5555
	public int QSValue;

	// Token: 0x040015B4 RID: 5556
	public string RequirementText;

	// Token: 0x040015B5 RID: 5557
	public int WarID;

	// Token: 0x040015B6 RID: 5558
	public float WarProgress;

	// Token: 0x040015B7 RID: 5559
	public int SortOrder;

	// Token: 0x040015B8 RID: 5560
	public int ClassID;

	// Token: 0x040015B9 RID: 5561
	public int ClassRank;

	// Token: 0x040015BA RID: 5562
	public bool IsNotBuyable;

	// Token: 0x040015BB RID: 5563
	public int TokenID;

	// Token: 0x040015BC RID: 5564
	public int TokenQty;

	// Token: 0x040015BD RID: 5565
	public bool IsScaling;

	// Token: 0x040015BE RID: 5566
	public int MapLevel;

	// Token: 0x040015BF RID: 5567
	public int MapMaxLevel;

	// Token: 0x040015C0 RID: 5568
	public int ScaleMapOverride;

	// Token: 0x040015C1 RID: 5569
	public int GloryLevel;
}
