using System;
using StatCurves;

namespace Assets.Scripts.Game
{
	// Token: 0x02000803 RID: 2051
	public static class ItemIcons
	{
		// Token: 0x060038BB RID: 14523 RVA: 0x00185FEE File Offset: 0x001841EE
		public static string GetCosmeticIconBySlot(EquipItemSlot equipSlot)
		{
			switch (equipSlot)
			{
			case EquipItemSlot.Weapon:
				return "cosmetic_sword";
			case EquipItemSlot.Pistol:
				return "cosmetic_gun";
			case EquipItemSlot.Bow:
				return "cosmetic_bow";
			case EquipItemSlot.FishingRod:
				return "cosmetic_fishingrod";
			}
			return "cosmetic_mask";
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x0018602C File Offset: 0x0018422C
		private static string GetSpellforgedTypeIcon(ItemType itemType)
		{
			switch (itemType)
			{
			case ItemType.Class:
			case ItemType.Armor:
				return "Icon-Spellforged-Armor";
			case ItemType.Robe:
				return "Icon-Spellforged-Robe";
			case ItemType.Belt:
				return "Icon-Spellforged-Belt";
			case ItemType.Gloves:
				return "Icon-Spellforged-Gloves";
			case ItemType.Boots:
				return "Icon-Spellforged-Boots";
			case ItemType.Shoulders:
				return "Icon-Spellforged-Shoulders";
			case ItemType.Back:
				return "Icon-Spellforged-Cape";
			case ItemType.Helm:
				return "Icon-Spellforged-Helm";
			case ItemType.Sword:
				return "Icon-Spellforged-Weapon";
			case ItemType.Pistol:
				return "Icon-Spellforged-Pistol";
			case ItemType.Bow:
				return "Icon-Spellforged-Bow";
			}
			return "Icon-Spellforged-Weapon";
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x001860E0 File Offset: 0x001842E0
		public static string GetTypeIcon(ItemType itemType, bool isSpellforged)
		{
			if (isSpellforged)
			{
				return ItemIcons.GetSpellforgedTypeIcon(itemType);
			}
			switch (itemType)
			{
			case ItemType.Item:
				return "Icon-Itembag";
			case ItemType.Class:
			case ItemType.Armor:
				return "Icon-Armor";
			case ItemType.Robe:
				return "Icon-Robe";
			case ItemType.Belt:
				return "Icon-Belt";
			case ItemType.Gloves:
				return "Icon-Gloves";
			case ItemType.Boots:
				return "Icon-Boots";
			case ItemType.Shoulders:
				return "Icon-Shoulders";
			case ItemType.Back:
				return "Icon-Cape";
			case ItemType.Helm:
				return "Icon-Helm";
			case ItemType.Sword:
				return "Icon-Weapon";
			case ItemType.ClassToken:
				return "Icon-ClassToken";
			case ItemType.Pistol:
				return "Icon-Pistol";
			case ItemType.Pet:
				return "Icon-Pet";
			case ItemType.FishingRod:
				return "Icon-FishingRod";
			case ItemType.Bow:
				return "Icon-Bow";
			case ItemType.Fish:
				return "Icon-Fish";
			case ItemType.Bobber:
				return "Icon-Bobber";
			}
			return "Icon-Itembag";
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x001861D4 File Offset: 0x001843D4
		public static string GetChestIcon(RarityType rarity)
		{
			switch (rarity)
			{
			case RarityType.Common:
				return "CommonChestImage";
			case RarityType.Uncommon:
				return "CommonChestImage";
			case RarityType.Rare:
				return "RareChestImage";
			case RarityType.Epic:
				return "EpicChestImage";
			case RarityType.Legendary:
				return "FrostvalChestImage";
			default:
				return "CommonChestImage";
			}
		}
	}
}
