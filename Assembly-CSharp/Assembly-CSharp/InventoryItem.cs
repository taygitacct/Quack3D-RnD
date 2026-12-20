using System;

// Token: 0x02000307 RID: 775
public class InventoryItem : Item
{
	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06001992 RID: 6546 RVA: 0x000A379F File Offset: 0x000A199F
	public bool IsEquipped
	{
		get
		{
			return this.EquipID > InventoryItem.Equip.None;
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x06001993 RID: 6547 RVA: 0x000A37AA File Offset: 0x000A19AA
	public bool IsStatEquip
	{
		get
		{
			return this.EquipID == InventoryItem.Equip.Stat;
		}
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x06001994 RID: 6548 RVA: 0x000A37B5 File Offset: 0x000A19B5
	public bool IsCosmeticEquip
	{
		get
		{
			return this.EquipID == InventoryItem.Equip.Cosmetic;
		}
	}

	// Token: 0x17000331 RID: 817
	// (get) Token: 0x06001995 RID: 6549 RVA: 0x000A37C0 File Offset: 0x000A19C0
	// (set) Token: 0x06001996 RID: 6550 RVA: 0x000A37C8 File Offset: 0x000A19C8
	public long CharItemID { get; set; }

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06001997 RID: 6551 RVA: 0x000A37D1 File Offset: 0x000A19D1
	// (set) Token: 0x06001998 RID: 6552 RVA: 0x000A37D9 File Offset: 0x000A19D9
	public int TransferID { get; set; }

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06001999 RID: 6553 RVA: 0x000A37E2 File Offset: 0x000A19E2
	// (set) Token: 0x0600199A RID: 6554 RVA: 0x000A37EA File Offset: 0x000A19EA
	public int BankID { get; set; }

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x0600199B RID: 6555 RVA: 0x000A37F3 File Offset: 0x000A19F3
	// (set) Token: 0x0600199C RID: 6556 RVA: 0x000A37FB File Offset: 0x000A19FB
	public InventoryItem.Equip EquipID { get; set; }

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x0600199D RID: 6557 RVA: 0x000A3804 File Offset: 0x000A1A04
	// (set) Token: 0x0600199E RID: 6558 RVA: 0x000A380C File Offset: 0x000A1A0C
	public int InvLevel { get; set; }

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x0600199F RID: 6559 RVA: 0x000A3815 File Offset: 0x000A1A15
	// (set) Token: 0x060019A0 RID: 6560 RVA: 0x000A381D File Offset: 0x000A1A1D
	public int InvTimesInfusable { get; set; }

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x060019A1 RID: 6561 RVA: 0x000A3826 File Offset: 0x000A1A26
	public bool InInventory
	{
		get
		{
			return this.BankID == 0;
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x060019A2 RID: 6562 RVA: 0x000A3831 File Offset: 0x000A1A31
	// (set) Token: 0x060019A3 RID: 6563 RVA: 0x000A3839 File Offset: 0x000A1A39
	public string Tags { get; set; }

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x060019A4 RID: 6564 RVA: 0x000A3842 File Offset: 0x000A1A42
	public bool IsMine
	{
		get
		{
			return this.OwnerCharID == 0 || Session.MyPlayerData == null || Session.MyPlayerData.ID <= 0 || this.OwnerCharID == Session.MyPlayerData.ID;
		}
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x060019A5 RID: 6565 RVA: 0x000A3874 File Offset: 0x000A1A74
	public string OwnerName
	{
		get
		{
			Player player;
			if (this.OwnerCharID > 0 && Session.Account != null && Session.Account.chars.TryGetValue(this.OwnerCharID, out player) && !string.IsNullOrEmpty(player.name))
			{
				return player.name;
			}
			return null;
		}
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x060019A6 RID: 6566 RVA: 0x000A38C0 File Offset: 0x000A1AC0
	protected override string AccountItemText
	{
		get
		{
			string ownerName = this.OwnerName;
			string text = (ownerName != null) ? ("Account Item - Obtained by " + ownerName) : "Account Item";
			if (this.OtherCopiesNotShown == 1)
			{
				text += " (+1 more on another character, see Account view)";
			}
			else if (this.OtherCopiesNotShown > 1)
			{
				text = text + " (+" + this.OtherCopiesNotShown.ToString() + " more on your other characters, see Account view)";
			}
			return text;
		}
	}

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x060019A7 RID: 6567 RVA: 0x000A3927 File Offset: 0x000A1B27
	public override int DisplayTimesInfusable
	{
		get
		{
			return this.InvTimesInfusable;
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x060019A8 RID: 6568 RVA: 0x000A392F File Offset: 0x000A1B2F
	public override int DisplayLevel
	{
		get
		{
			return this.InvLevel;
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x060019A9 RID: 6569 RVA: 0x000A3937 File Offset: 0x000A1B37
	public override float DisplayMaxHealth
	{
		get
		{
			return this.InvMaxHealth;
		}
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x060019AA RID: 6570 RVA: 0x000A393F File Offset: 0x000A1B3F
	public override float DisplayAttack
	{
		get
		{
			return this.InvAttack;
		}
	}

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x060019AB RID: 6571 RVA: 0x000A3947 File Offset: 0x000A1B47
	public override float DisplayArmor
	{
		get
		{
			return this.InvArmor;
		}
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x060019AC RID: 6572 RVA: 0x000A394F File Offset: 0x000A1B4F
	public override float DisplayEvasion
	{
		get
		{
			return this.InvEvasion;
		}
	}

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x060019AD RID: 6573 RVA: 0x000A3957 File Offset: 0x000A1B57
	public override float DisplayCrit
	{
		get
		{
			return this.InvCrit;
		}
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x060019AE RID: 6574 RVA: 0x000A395F File Offset: 0x000A1B5F
	public override float DisplayHaste
	{
		get
		{
			return this.InvHaste;
		}
	}

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x060019AF RID: 6575 RVA: 0x000A3968 File Offset: 0x000A1B68
	public int SellPrice
	{
		get
		{
			if (this.IsCollectionItem)
			{
				return 0;
			}
			float num = this.OverrideSellback ? this.SellbackMultiplier : 0.1f;
			return (int)((float)this.Cost * num);
		}
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x000A39A0 File Offset: 0x000A1BA0
	public override string GetDescription()
	{
		string text = base.GetDescription();
		text += ((base.IsRemovable && this.SellPrice > 0 && !this.IsLootBoxItem) ? ("\n[935C0F]Sell Price: " + this.SellPrice.ToString() + " Gold[-]") : "");
		if (this.ShopID > 0)
		{
			if (this.CollectionBadgeID > 0)
			{
				text = text + "\n[166d00]" + this.ShopName + " Item.[-]";
			}
			else
			{
				text += (this.IsSeasonal ? ("\n[166d00]Obtained: " + this.DateAcquired.Year.ToString() + "[-]") : "");
			}
		}
		else
		{
			text += (this.IsSeasonal ? ("\n[166d00]Obtained: " + this.DateAcquired.Year.ToString() + "[-]") : "");
		}
		return text;
	}

	// Token: 0x0400130C RID: 4876
	public DateTime DateAcquired;

	// Token: 0x0400130D RID: 4877
	public float InvMaxHealth;

	// Token: 0x0400130E RID: 4878
	public float InvAttack;

	// Token: 0x0400130F RID: 4879
	public float InvEvasion;

	// Token: 0x04001310 RID: 4880
	public float InvCrit;

	// Token: 0x04001311 RID: 4881
	public float InvHaste;

	// Token: 0x04001312 RID: 4882
	public float InvArmor;

	// Token: 0x04001313 RID: 4883
	public int modifierID;

	// Token: 0x04001314 RID: 4884
	public ItemModifier modifier;

	// Token: 0x04001315 RID: 4885
	public int ShopID;

	// Token: 0x04001316 RID: 4886
	public bool IsCollectionItem;

	// Token: 0x04001317 RID: 4887
	public int CollectionBadgeID;

	// Token: 0x04001318 RID: 4888
	public string ShopName;

	// Token: 0x0400131A RID: 4890
	public int OwnerCharID;

	// Token: 0x0400131B RID: 4891
	public int OtherCopiesNotShown;

	// Token: 0x02000AD5 RID: 2773
	public enum Equip
	{
		// Token: 0x040043C0 RID: 17344
		None,
		// Token: 0x040043C1 RID: 17345
		Stat,
		// Token: 0x040043C2 RID: 17346
		Cosmetic
	}
}
