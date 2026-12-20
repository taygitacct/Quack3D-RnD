using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using StatCurves;
using UnityEngine;

// Token: 0x02000309 RID: 777
public class Item : EquipItem, IUIItem
{
	// Token: 0x17000346 RID: 838
	// (get) Token: 0x060019B4 RID: 6580 RVA: 0x000A3AE9 File Offset: 0x000A1CE9
	public virtual int DisplayLevel
	{
		get
		{
			return this.Level;
		}
	}

	// Token: 0x17000347 RID: 839
	// (get) Token: 0x060019B5 RID: 6581 RVA: 0x000A3AF1 File Offset: 0x000A1CF1
	public virtual int DisplayPowerOffset
	{
		get
		{
			return this.PowerOffset;
		}
	}

	// Token: 0x17000348 RID: 840
	// (get) Token: 0x060019B6 RID: 6582 RVA: 0x000A3AF9 File Offset: 0x000A1CF9
	public virtual float DisplayMaxHealth
	{
		get
		{
			return this.MaxHealth;
		}
	}

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x060019B7 RID: 6583 RVA: 0x000A3B01 File Offset: 0x000A1D01
	public virtual float DisplayAttack
	{
		get
		{
			return this.Attack;
		}
	}

	// Token: 0x1700034A RID: 842
	// (get) Token: 0x060019B8 RID: 6584 RVA: 0x000A3B09 File Offset: 0x000A1D09
	public virtual float DisplayArmor
	{
		get
		{
			return this.Armor;
		}
	}

	// Token: 0x1700034B RID: 843
	// (get) Token: 0x060019B9 RID: 6585 RVA: 0x000A3B11 File Offset: 0x000A1D11
	public virtual float DisplayEvasion
	{
		get
		{
			return this.Evasion;
		}
	}

	// Token: 0x1700034C RID: 844
	// (get) Token: 0x060019BA RID: 6586 RVA: 0x000A3B19 File Offset: 0x000A1D19
	public virtual float DisplayCrit
	{
		get
		{
			return this.Crit;
		}
	}

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x060019BB RID: 6587 RVA: 0x000A3B21 File Offset: 0x000A1D21
	public virtual float DisplayHaste
	{
		get
		{
			return this.Haste;
		}
	}

	// Token: 0x1700034E RID: 846
	// (get) Token: 0x060019BC RID: 6588 RVA: 0x000A3B29 File Offset: 0x000A1D29
	public virtual int DisplayTimesInfusable
	{
		get
		{
			return this.timesInfusable;
		}
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x000A3B31 File Offset: 0x000A1D31
	public Item()
	{
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x000A3B40 File Offset: 0x000A1D40
	public Item(Item item, int qty) : base(item)
	{
		this.Name = item.Name;
		this.Desc = item.Desc;
		this.Cost = item.Cost;
		this.Level = item.Level;
		this.Type = item.Type;
		this.Icon = item.Icon;
		this.Rarity = item.Rarity;
		this.MaxHealth = item.MaxHealth;
		this.Attack = item.Attack;
		this.Armor = item.Armor;
		this.Evasion = item.Evasion;
		this.Crit = item.Crit;
		this.Haste = item.Haste;
		this.MaxStack = item.MaxStack;
		this.SpellID = item.SpellID;
		this.IsMC = item.IsMC;
		this.Qty = qty;
		this.IsUnique = item.IsUnique;
		this.IsNontransferable = item.IsNontransferable;
		this.IsLootBoxItem = item.IsLootBoxItem;
		this.TravelParams = item.TravelParams;
		this.Action = item.Action;
		this.TradeSkillLevel = item.TradeSkillLevel;
		this.TradeSkillID = item.TradeSkillID;
		this.PowerOffset = item.PowerOffset;
		this.timesInfusable = item.timesInfusable;
		this.MaxHealthControl = item.MaxHealthControl;
		this.AttackControl = item.AttackControl;
		this.ArmorControl = item.ArmorControl;
		this.EvasionControl = item.EvasionControl;
		this.CritControl = item.CritControl;
		this.HasteControl = item.HasteControl;
		this.MapAssetID = item.MapAssetID;
		this.MapID = item.MapID;
		this.ImagePath = item.ImagePath;
		this.IsNotUsingRiderPrefix = item.IsNotUsingRiderPrefix;
		this.HideRiderWeaponLeft = item.HideRiderWeaponLeft;
		this.HideRiderWeaponRight = item.HideRiderWeaponRight;
		this.IsRiderSheathed = item.IsRiderSheathed;
		this.HideRiderBack = item.HideRiderBack;
		this.FemaleRiderOffsetX = item.FemaleRiderOffsetX;
		this.FemaleRiderOffsetY = item.FemaleRiderOffsetY;
		this.FemaleRiderOffsetZ = item.FemaleRiderOffsetZ;
		this.MaleRiderOffsetX = item.MaleRiderOffsetX;
		this.MaleRiderOffsetY = item.MaleRiderOffsetY;
		this.MaleRiderOffsetZ = item.MaleRiderOffsetZ;
		this.IsAccountWide = item.IsAccountWide;
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x060019BF RID: 6591 RVA: 0x000A3D8A File Offset: 0x000A1F8A
	public bool IsHidden
	{
		get
		{
			return this.Type == ItemType.Chest;
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x060019C0 RID: 6592 RVA: 0x000A3D98 File Offset: 0x000A1F98
	public bool TakesBagSpace
	{
		get
		{
			return this.Type != ItemType.Chest && this.Type != ItemType.Token && this.Type != ItemType.ClassToken && this.Type != ItemType.Crystal && this.Type != ItemType.Pet && this.Type != ItemType.Moment && this.Type != ItemType.HouseItem && this.Type != ItemType.Map && !this.IsResource && !this.IsTravelForm && !this.IsAccountWide;
		}
	}

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000A3E10 File Offset: 0x000A2010
	public bool IsRemovable
	{
		get
		{
			return this.TakesBagSpace || this.IsResource;
		}
	}

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x060019C2 RID: 6594 RVA: 0x000A3E22 File Offset: 0x000A2022
	public bool IsResource
	{
		get
		{
			return this.Type == ItemType.Fish || this.Type == ItemType.Ore;
		}
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x000A3E3C File Offset: 0x000A203C
	public string GetToolTip(bool showStats = true)
	{
		string str = string.Concat(new string[]
		{
			"[",
			this.RarityColor,
			"]",
			this.Name,
			"[-]"
		});
		str = str + "\n" + this.GetTagline(showStats);
		if (showStats && this.HasStats)
		{
			str = str + "\n" + Session.MyPlayerData.GetComparisonStatText(this) + "[-]";
		}
		return str + "\n" + this.GetDescription();
	}

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x060019C4 RID: 6596 RVA: 0x000A3ED2 File Offset: 0x000A20D2
	public string ToolTipText
	{
		get
		{
			return this.GetToolTip(true);
		}
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x060019C5 RID: 6597 RVA: 0x000A3EDB File Offset: 0x000A20DB
	protected virtual string AccountItemText
	{
		get
		{
			return "Account Item";
		}
	}

	// Token: 0x060019C6 RID: 6598 RVA: 0x000A3EE4 File Offset: 0x000A20E4
	public virtual string GetDescription()
	{
		string text = string.IsNullOrEmpty(this.Desc) ? "" : ("[37200D]" + this.Desc + "[-]");
		EffectTemplate.EffectGroup effectGroup = this.GetEffectGroup();
		if (effectGroup != EffectTemplate.EffectGroup.None)
		{
			text = text + "\n[000000]One " + effectGroup.ToString() + " effect can be active at a time.";
		}
		if (this.TravelParams != null && (this.Type == ItemType.Item || this.Type == ItemType.Consumable || this.Type == ItemType.Mount || this.Type == ItemType.TravelForm))
		{
			text = text + "\n[892800]Travel Speed: [-][D73D00]" + this.TravelParams.SpeedText + "[-]";
		}
		text += this.GetSpellDescription();
		text += "\n";
		if (base.IsTool)
		{
			string text2 = (this.TradeSkillLevel > Entities.Instance.me.tradeSkillLevel[this.TradeSkillID]) ? "[ad0000]" : "[000000]";
			text = string.Concat(new string[]
			{
				text,
				"\n",
				text2,
				"Required ",
				Enum.GetName(typeof(TradeSkillType), this.TradeSkillID),
				" Level: ",
				this.TradeSkillLevel.ToString(),
				"[-]"
			});
		}
		else if (this.IsEquipType)
		{
			string text3 = (this.DisplayLevel > Entities.Instance.me.Level) ? "[ad0000]" : "[000000]";
			text = string.Concat(new string[]
			{
				text,
				"\n",
				text3,
				"Required Level: ",
				this.DisplayLevel.ToString(),
				"[-]"
			});
		}
		text += ((this.MaxStack > 1) ? ("\n[000000]Stack size: " + this.MaxStack.ToString() + "[-]") : "");
		text += (this.IsGuardian ? "\n[007778]Guardian Only[-]" : "");
		text += (this.IsUnique ? "\n[007778]Unique Item[-]" : "");
		text += (this.IsAccountWide ? ("\n[770078]" + this.AccountItemText + "[-]") : "");
		return text.Trim();
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x000A4143 File Offset: 0x000A2343
	public virtual string GetDescriptionForGuildPower()
	{
		return ("" + this.GetSpellEffectsDescription() + "\n").Trim();
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x000A4164 File Offset: 0x000A2364
	public virtual string GetDescriptionForGuildPowerConfirmation()
	{
		return (string.IsNullOrEmpty(this.Desc) ? "" : ("[37200D]" + this.Desc + "[-]")).Trim();
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x000A4194 File Offset: 0x000A2394
	public string GetSpellDescription()
	{
		if (this.SpellID == 0)
		{
			return "";
		}
		SpellTemplate spell = this.GetSpell();
		if (spell == null)
		{
			return "";
		}
		if (this.Type != ItemType.Item && this.Type != ItemType.Consumable && this.Type != ItemType.Mount && this.Type != ItemType.TravelForm)
		{
			return "";
		}
		return spell.GetDescriptionForItem(this.Level);
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x000A41F8 File Offset: 0x000A23F8
	public string GetSpellEffectsDescription()
	{
		if (this.SpellID == 0)
		{
			return "";
		}
		SpellTemplate spell = this.GetSpell();
		if (spell == null)
		{
			return "";
		}
		return spell.GetDescriptionForItemWithoutBaseSpellInfo(this.Level);
	}

	// Token: 0x060019CB RID: 6603 RVA: 0x000A422F File Offset: 0x000A242F
	public SpellTemplate GetSpell()
	{
		return SpellTemplates.Get(this.SpellID, Entities.Instance.me.effects, Entities.Instance.me.ScaledClassRank, Entities.Instance.me.EquippedClassID, 0);
	}

	// Token: 0x060019CC RID: 6604 RVA: 0x000A426C File Offset: 0x000A246C
	public EffectTemplate.EffectGroup GetEffectGroup()
	{
		SpellTemplate spell = this.GetSpell();
		if (spell == null)
		{
			return EffectTemplate.EffectGroup.None;
		}
		return (from action in spell.descSpellActions
		from effect in action.spellEffects
		where effect.effectT.effectGroup > EffectTemplate.EffectGroup.None
		select effect.effectT.effectGroup).FirstOrDefault<EffectTemplate.EffectGroup>();
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x060019CD RID: 6605 RVA: 0x000A431B File Offset: 0x000A251B
	public string RarityColor
	{
		get
		{
			return Item.GetRarityColor(this.Rarity, false);
		}
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x060019CE RID: 6606 RVA: 0x000A4329 File Offset: 0x000A2529
	public string RarityColorDarkBG
	{
		get
		{
			return Item.GetRarityColor(this.Rarity, true);
		}
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x060019CF RID: 6607 RVA: 0x000A4337 File Offset: 0x000A2537
	public string ChatRarityColor
	{
		get
		{
			return Item.GetChatRarityColor(this.Rarity);
		}
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x000A4344 File Offset: 0x000A2544
	public static string GetRarityColor(RarityType rarity, bool darkBackground = false)
	{
		if (!Item.RarityColorMap.ContainsKey(rarity))
		{
			return Item.RarityColorMap[RarityType.Junk];
		}
		if (darkBackground && rarity == RarityType.Common)
		{
			return "FFFFFF";
		}
		return Item.RarityColorMap[rarity];
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x000A4377 File Offset: 0x000A2577
	public static string GetChatRarityColor(RarityType rarity)
	{
		if (Item.ChatRarityColorMap.ContainsKey(rarity))
		{
			return Item.ChatRarityColorMap[rarity];
		}
		return Item.ChatRarityColorMap[RarityType.Junk];
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x060019D2 RID: 6610 RVA: 0x000A43A0 File Offset: 0x000A25A0
	public bool HasStats
	{
		get
		{
			return this.Type != ItemType.HouseItem && this.Type != ItemType.Map && (this.DisplayMaxHealth != 0f || this.DisplayAttack != 0f || this.DisplayArmor != 0f || this.DisplayEvasion != 0f || this.DisplayCrit != 0f || this.DisplayHaste != 0f);
		}
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x060019D3 RID: 6611 RVA: 0x000A4416 File Offset: 0x000A2616
	// (set) Token: 0x060019D4 RID: 6612 RVA: 0x000A4443 File Offset: 0x000A2643
	public string Icon
	{
		get
		{
			if (string.IsNullOrEmpty(this.icon))
			{
				return this.TypeIcon;
			}
			if (this.Icons.Length == 0)
			{
				return "";
			}
			return this.Icons[0];
		}
		set
		{
			this.icon = value;
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x060019D5 RID: 6613 RVA: 0x000A444C File Offset: 0x000A264C
	public string[] Icons
	{
		get
		{
			return this.icon.Split(',', StringSplitOptions.None);
		}
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x060019D6 RID: 6614 RVA: 0x000A445C File Offset: 0x000A265C
	public string IconFg
	{
		get
		{
			if (string.IsNullOrEmpty(this.icon))
			{
				return "";
			}
			if (this.Icons.Length <= 1)
			{
				return "";
			}
			return this.Icons[1];
		}
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x060019D7 RID: 6615 RVA: 0x000A448A File Offset: 0x000A268A
	public bool IsSpellforged
	{
		get
		{
			return this.OnHitSpellID > 0 || this.OnEquipSpellID > 0;
		}
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x060019D8 RID: 6616 RVA: 0x000A44A0 File Offset: 0x000A26A0
	public string TypeIcon
	{
		get
		{
			return ItemIcons.GetTypeIcon(this.Type, this.IsSpellforged);
		}
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x060019D9 RID: 6617 RVA: 0x000A44B3 File Offset: 0x000A26B3
	public bool IsEquipType
	{
		get
		{
			return base.EquipSlot != EquipItemSlot.None && this.Type != ItemType.Map && this.Type != ItemType.HouseItem;
		}
	}

	// Token: 0x1700035F RID: 863
	// (get) Token: 0x060019DA RID: 6618 RVA: 0x000A44D8 File Offset: 0x000A26D8
	public bool CanBeEquipped
	{
		get
		{
			return this.IsEquipType && (this.IsCosmetic || Entities.Instance.me.Level >= this.Level) && (!base.IsTool || Entities.Instance.me.tradeSkillLevel[this.TradeSkillID] >= this.TradeSkillLevel) && (!this.IsGuardian || Session.MyPlayerData.IsGuardian());
		}
	}

	// Token: 0x17000360 RID: 864
	// (get) Token: 0x060019DB RID: 6619 RVA: 0x000A454C File Offset: 0x000A274C
	public bool HasPreview
	{
		get
		{
			return this.IsEquipType || this.TravelParams != null || this.Type == ItemType.HouseItem || this.Type == ItemType.Map;
		}
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x060019DC RID: 6620 RVA: 0x000A4574 File Offset: 0x000A2774
	public bool IsUsable
	{
		get
		{
			return (this.SpellID > 0 || this.Action != null) && base.EquipSlot != EquipItemSlot.Pet;
		}
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x060019DD RID: 6621 RVA: 0x000A4596 File Offset: 0x000A2796
	public string ChestSprite
	{
		get
		{
			return ItemIcons.GetChestIcon(this.Rarity);
		}
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x060019DE RID: 6622 RVA: 0x000A45A3 File Offset: 0x000A27A3
	protected float RarityLevelDiff
	{
		get
		{
			return ItemRarity.GetItemRarity(this.Rarity).levelDiff;
		}
	}

	// Token: 0x060019DF RID: 6623 RVA: 0x000A45B8 File Offset: 0x000A27B8
	public int GetCombatPower()
	{
		if (!ItemSlots.IsPowerSlot(base.EquipSlot) || this.IsCosmetic)
		{
			return 0;
		}
		float num = (float)this.DisplayLevel + this.RarityLevelDiff;
		float num2 = (float)(Mathf.FloorToInt(num * 20f) + this.DisplayPowerOffset);
		if (base.ID == 11045 || base.ID == 8663)
		{
			num2 = (float)Mathf.FloorToInt(num * 20f) + (float)this.DisplayPowerOffset * 0.02002f;
		}
		else
		{
			num2 = (float)(Mathf.FloorToInt(num * 20f) + this.DisplayPowerOffset);
		}
		if (num2 <= 1f)
		{
			return 1;
		}
		return (int)num2;
	}

	// Token: 0x060019E0 RID: 6624 RVA: 0x000A465C File Offset: 0x000A285C
	public int GetTradeSkillPower()
	{
		if (!base.IsTool || this.IsCosmetic)
		{
			return 0;
		}
		float num = (float)(Mathf.FloorToInt(((float)this.TradeSkillLevel + this.RarityLevelDiff) * 20f) + this.DisplayPowerOffset);
		if (num <= 1f)
		{
			return 1;
		}
		return (int)num;
	}

	// Token: 0x060019E1 RID: 6625 RVA: 0x000A46AC File Offset: 0x000A28AC
	public string GetTypeText()
	{
		ItemType type = this.Type;
		if (type != ItemType.Item)
		{
			if (type != ItemType.QuestItem)
			{
				switch (type)
				{
				case ItemType.Sword:
					return "Melee Weapon";
				case ItemType.Consumable:
				{
					if (this.TravelParams != null)
					{
						return "Consumable - Travel Form";
					}
					EffectTemplate.EffectGroup effectGroup = this.GetEffectGroup();
					if (effectGroup != EffectTemplate.EffectGroup.None)
					{
						return "Consumable - " + effectGroup.ToString();
					}
					return "Consumable";
				}
				case ItemType.ClassToken:
					return "Class Token";
				case ItemType.Pistol:
					return "Gun";
				case ItemType.Crystal:
					return "Travel Crystal";
				case ItemType.FishingRod:
					return "Fishing Rod";
				case ItemType.PickAxe:
					return "Pickaxe";
				case ItemType.HouseItem:
					return "House Item";
				case ItemType.Map:
					return "House Plan";
				case ItemType.BackAccessory:
					return "Back Accessory";
				case ItemType.HeroicSkill:
					return "Heroic Skill";
				}
				return this.Type.ToString();
			}
			return "Quest Item";
		}
		else
		{
			if (!this.IsUsable)
			{
				return this.Type.ToString();
			}
			if (this.TravelParams == null)
			{
				return "Reusable";
			}
			return "Travel Form";
		}
	}

	// Token: 0x060019E2 RID: 6626 RVA: 0x000A47E3 File Offset: 0x000A29E3
	public static string GetSlotText(EquipItemSlot slot)
	{
		if (slot == EquipItemSlot.Weapon)
		{
			return "Melee Weapon";
		}
		if (slot != EquipItemSlot.Pistol)
		{
			return slot.ToString();
		}
		return "Gun";
	}

	// Token: 0x060019E3 RID: 6627 RVA: 0x000A480C File Offset: 0x000A2A0C
	public string GetTagline(bool showPower = true)
	{
		string text = "";
		if (base.IsTool)
		{
			if (Entities.Instance.me.tradeSkillLevel[this.TradeSkillID] < this.TradeSkillLevel)
			{
				text = string.Concat(new string[]
				{
					text,
					"[ad0000]",
					Enum.GetName(typeof(TradeSkillType), this.TradeSkillID),
					" Level ",
					this.TradeSkillLevel.ToString(),
					"[-][000000] "
				});
			}
			else
			{
				text += "[000000]";
			}
		}
		else if (ItemSlots.IsPowerSlot(base.EquipSlot))
		{
			if (Entities.Instance.me.Level < this.DisplayLevel)
			{
				text = text + "[ad0000]Level " + this.DisplayLevel.ToString() + "[-][000000] ";
			}
			else
			{
				text += "[000000]";
			}
		}
		else
		{
			text += "[000000]";
		}
		if (!showPower)
		{
			text = text + this.Rarity.ToString() + " ";
		}
		if (this.IsCosmetic)
		{
			text += "Cosmetic ";
		}
		else if (this.IsEquipType && base.EquipSlot != EquipItemSlot.Pet && showPower)
		{
			if (base.IsTool)
			{
				if (Entities.Instance.me.tradeSkillLevel[this.TradeSkillID] >= this.TradeSkillLevel)
				{
					text = text + "Power " + this.GetTradeSkillPower().ToString() + " ";
				}
			}
			else if (Entities.Instance.me.Level >= this.DisplayLevel)
			{
				text = text + "Power " + this.GetCombatPower().ToString() + " ";
			}
		}
		if (this.IsGuardian)
		{
			text += (Session.MyPlayerData.IsGuardian() ? "[000000]" : "[ad0000]");
			text += "Guardian [-]";
		}
		return text + "[000000]" + this.GetTypeText() + " [-]";
	}

	// Token: 0x060019E4 RID: 6628 RVA: 0x000A4A34 File Offset: 0x000A2C34
	public static int GetLootBoxItemTokenCost(RarityType rarity)
	{
		switch (rarity)
		{
		case RarityType.Rare:
			return 300;
		case RarityType.Epic:
			return 1000;
		case RarityType.Legendary:
			return 5000;
		}
		return 100;
	}

	// Token: 0x060019E5 RID: 6629 RVA: 0x000A4A77 File Offset: 0x000A2C77
	public static int GetLootBoxItemTokenSellPrice(RarityType rarity)
	{
		return Mathf.FloorToInt((float)Item.GetLootBoxItemTokenCost(rarity) / 5f);
	}

	// Token: 0x060019E6 RID: 6630 RVA: 0x000A4A8C File Offset: 0x000A2C8C
	public void RecalculateStats()
	{
		this.MaxHealth = (this.IsCosmetic ? 0f : GameCurves.GetRealItemStatValue(Stat.MaxHealth, this.MaxHealthControl, base.EquipSlot, (float)this.Level + this.RarityLevelDiff + (float)this.PowerOffset / 20f));
		this.Attack = (this.IsCosmetic ? 0f : GameCurves.GetRealItemStatValue(Stat.Attack, this.AttackControl, base.EquipSlot, (float)this.Level + this.RarityLevelDiff + (float)this.PowerOffset / 20f));
		this.Armor = (this.IsCosmetic ? 0f : GameCurves.GetRealItemStatValue(Stat.Armor, this.ArmorControl, base.EquipSlot, (float)this.Level + this.RarityLevelDiff + (float)this.PowerOffset / 20f));
		this.Evasion = (this.IsCosmetic ? 0f : GameCurves.GetRealItemStatValue(Stat.Evasion, this.EvasionControl, base.EquipSlot, (float)this.Level + this.RarityLevelDiff + (float)this.PowerOffset / 20f));
		this.Crit = (this.IsCosmetic ? 0f : GameCurves.GetRealItemStatValue(Stat.Crit, this.CritControl, base.EquipSlot, (float)this.Level + this.RarityLevelDiff + (float)this.PowerOffset / 20f));
		this.Haste = (this.IsCosmetic ? 0f : GameCurves.GetRealItemStatValue(Stat.Haste, this.HasteControl, base.EquipSlot, (float)this.Level + this.RarityLevelDiff + (float)this.PowerOffset / 20f));
	}

	// Token: 0x04001320 RID: 4896
	public const int TreasureShardID = 1742;

	// Token: 0x04001321 RID: 4897
	public string Name;

	// Token: 0x04001322 RID: 4898
	public string Desc;

	// Token: 0x04001323 RID: 4899
	public bool IsMC;

	// Token: 0x04001324 RID: 4900
	public int Cost;

	// Token: 0x04001325 RID: 4901
	public int Level;

	// Token: 0x04001326 RID: 4902
	public ItemType Type;

	// Token: 0x04001327 RID: 4903
	private string icon;

	// Token: 0x04001328 RID: 4904
	public int Qty;

	// Token: 0x04001329 RID: 4905
	public RarityType Rarity;

	// Token: 0x0400132A RID: 4906
	public float MaxHealthControl;

	// Token: 0x0400132B RID: 4907
	public float AttackControl;

	// Token: 0x0400132C RID: 4908
	public float ArmorControl;

	// Token: 0x0400132D RID: 4909
	public float EvasionControl;

	// Token: 0x0400132E RID: 4910
	public float CritControl;

	// Token: 0x0400132F RID: 4911
	public float HasteControl;

	// Token: 0x04001330 RID: 4912
	public float MaxHealth;

	// Token: 0x04001331 RID: 4913
	public float Attack;

	// Token: 0x04001332 RID: 4914
	public float Armor;

	// Token: 0x04001333 RID: 4915
	public float Evasion;

	// Token: 0x04001334 RID: 4916
	public float Crit;

	// Token: 0x04001335 RID: 4917
	public float Haste;

	// Token: 0x04001336 RID: 4918
	public int MaxStack = 1;

	// Token: 0x04001337 RID: 4919
	public int SpellID;

	// Token: 0x04001338 RID: 4920
	public bool OverrideSellback;

	// Token: 0x04001339 RID: 4921
	public float SellbackMultiplier;

	// Token: 0x0400133A RID: 4922
	public bool IsGuardian;

	// Token: 0x0400133B RID: 4923
	public bool IsSeasonal;

	// Token: 0x0400133C RID: 4924
	public bool IsUnique;

	// Token: 0x0400133D RID: 4925
	public bool IsNontransferable;

	// Token: 0x0400133E RID: 4926
	public bool IsCosmetic;

	// Token: 0x0400133F RID: 4927
	public bool IsCombat;

	// Token: 0x04001340 RID: 4928
	public bool IsTravelForm;

	// Token: 0x04001341 RID: 4929
	public bool IsLootBoxItem;

	// Token: 0x04001342 RID: 4930
	public bool IsNew;

	// Token: 0x04001343 RID: 4931
	public int timesInfusable;

	// Token: 0x04001344 RID: 4932
	public TravelParams TravelParams;

	// Token: 0x04001345 RID: 4933
	public ItemAction Action;

	// Token: 0x04001346 RID: 4934
	public int PowerOffset;

	// Token: 0x04001347 RID: 4935
	public int TradeSkillLevel;

	// Token: 0x04001348 RID: 4936
	public TradeSkillType TradeSkillID;

	// Token: 0x04001349 RID: 4937
	public int GuildLevel;

	// Token: 0x0400134A RID: 4938
	public int MapAssetID;

	// Token: 0x0400134B RID: 4939
	public int MapID;

	// Token: 0x0400134C RID: 4940
	public string ImagePath;

	// Token: 0x0400134D RID: 4941
	public int OnHitSpellID;

	// Token: 0x0400134E RID: 4942
	public int OnEquipSpellID;

	// Token: 0x0400134F RID: 4943
	public bool IsNotUsingRiderPrefix;

	// Token: 0x04001350 RID: 4944
	public bool HideRiderWeaponLeft;

	// Token: 0x04001351 RID: 4945
	public bool HideRiderWeaponRight;

	// Token: 0x04001352 RID: 4946
	public bool IsRiderSheathed;

	// Token: 0x04001353 RID: 4947
	public bool HideRiderBack;

	// Token: 0x04001354 RID: 4948
	public float FemaleRiderOffsetX;

	// Token: 0x04001355 RID: 4949
	public float FemaleRiderOffsetY;

	// Token: 0x04001356 RID: 4950
	public float FemaleRiderOffsetZ;

	// Token: 0x04001357 RID: 4951
	public float MaleRiderOffsetX;

	// Token: 0x04001358 RID: 4952
	public float MaleRiderOffsetY;

	// Token: 0x04001359 RID: 4953
	public float MaleRiderOffsetZ;

	// Token: 0x0400135A RID: 4954
	public int RiderPose;

	// Token: 0x0400135B RID: 4955
	public bool IsAccountWide;

	// Token: 0x0400135C RID: 4956
	public static Dictionary<RarityType, string> RarityColorMap = new Dictionary<RarityType, string>
	{
		{
			RarityType.Junk,
			"4D4D4D"
		},
		{
			RarityType.Common,
			"000000"
		},
		{
			RarityType.Uncommon,
			"005000"
		},
		{
			RarityType.Rare,
			"003E63"
		},
		{
			RarityType.Epic,
			"61008C"
		},
		{
			RarityType.Legendary,
			"C03E00"
		}
	};

	// Token: 0x0400135D RID: 4957
	public static Dictionary<RarityType, string> ChatRarityColorMap = new Dictionary<RarityType, string>
	{
		{
			RarityType.Junk,
			"444444"
		},
		{
			RarityType.Common,
			"FFFFFF"
		},
		{
			RarityType.Uncommon,
			"00BC00"
		},
		{
			RarityType.Rare,
			"227fFF"
		},
		{
			RarityType.Epic,
			"C031FF"
		},
		{
			RarityType.Legendary,
			"FF9C1E"
		}
	};
}
