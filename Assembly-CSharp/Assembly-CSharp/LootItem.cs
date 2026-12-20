using System;
using StatCurves;

// Token: 0x0200031A RID: 794
public class LootItem : Item
{
	// Token: 0x17000368 RID: 872
	// (get) Token: 0x06001A46 RID: 6726 RVA: 0x000A7337 File Offset: 0x000A5537
	public override int DisplayLevel
	{
		get
		{
			return this.InvLevel;
		}
	}

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x06001A47 RID: 6727 RVA: 0x000A733F File Offset: 0x000A553F
	public override int DisplayPowerOffset
	{
		get
		{
			return this.InvPowerOffset;
		}
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x06001A48 RID: 6728 RVA: 0x000A7347 File Offset: 0x000A5547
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

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x06001A49 RID: 6729 RVA: 0x000A7385 File Offset: 0x000A5585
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

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x06001A4A RID: 6730 RVA: 0x000A73C3 File Offset: 0x000A55C3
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

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x06001A4B RID: 6731 RVA: 0x000A7401 File Offset: 0x000A5601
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

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x06001A4C RID: 6732 RVA: 0x000A743F File Offset: 0x000A563F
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

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x06001A4D RID: 6733 RVA: 0x000A747D File Offset: 0x000A567D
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

	// Token: 0x040013C6 RID: 5062
	public int LootItemID;

	// Token: 0x040013C7 RID: 5063
	public int LootBagID;

	// Token: 0x040013C8 RID: 5064
	public int ItemID;

	// Token: 0x040013C9 RID: 5065
	public int LooterID;

	// Token: 0x040013CA RID: 5066
	public int InvLevel;

	// Token: 0x040013CB RID: 5067
	public int InvPowerOffset;

	// Token: 0x040013CC RID: 5068
	public int RarityModifier;

	// Token: 0x02000AE4 RID: 2788
	public class LootItemAddress
	{
		// Token: 0x0600446F RID: 17519 RVA: 0x001B61A4 File Offset: 0x001B43A4
		public LootItemAddress()
		{
		}

		// Token: 0x06004470 RID: 17520 RVA: 0x001B61AC File Offset: 0x001B43AC
		public LootItemAddress(int lootbagID, int lootItemID)
		{
			this.LootBagID = lootbagID;
			this.LootItemID = lootItemID;
		}

		// Token: 0x0400441A RID: 17434
		public int LootBagID;

		// Token: 0x0400441B RID: 17435
		public int LootItemID;
	}
}
