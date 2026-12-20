using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x02000687 RID: 1671
public class UIInventoryItem : UIItem
{
	// Token: 0x170004BD RID: 1213
	// (get) Token: 0x06002DB5 RID: 11701 RVA: 0x00122EBB File Offset: 0x001210BB
	// (set) Token: 0x06002DB6 RID: 11702 RVA: 0x00122EC3 File Offset: 0x001210C3
	public UIInventory.FilterType FilterType { get; private set; }

	// Token: 0x06002DB7 RID: 11703 RVA: 0x00122ECC File Offset: 0x001210CC
	public override void Init(Item item)
	{
		base.Init(item);
		InventoryItem inventoryItem = item as InventoryItem;
		if (inventoryItem != null)
		{
			this.ShowIcon(inventoryItem);
			this.ShowNotif(inventoryItem);
			this.ShowModifier(inventoryItem);
		}
		else
		{
			if (this.IconEquipped != null)
			{
				this.IconEquipped.gameObject.SetActive(false);
			}
			if (this.IconCostume != null)
			{
				this.IconCostume.gameObject.SetActive(false);
			}
			if (this.IconNew != null)
			{
				this.IconNew.gameObject.SetActive(false);
			}
		}
		if (this.EmptySlot != null)
		{
			this.InvItemParent.SetActive(true);
			this.EmptySlot.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002DB8 RID: 11704 RVA: 0x00122F89 File Offset: 0x00121189
	public void InitAsEquipSlot(UIInventory.FilterType filterType)
	{
		this.Item = null;
		this.FilterType = filterType;
		this.EmptySlot.Init(filterType);
		this.EmptySlot.gameObject.SetActive(true);
		this.InvItemParent.SetActive(false);
	}

	// Token: 0x06002DB9 RID: 11705 RVA: 0x00122FC4 File Offset: 0x001211C4
	private void ShowIcon(InventoryItem inventoryItem)
	{
		if (this.IconEquipped != null)
		{
			this.IconEquipped.color = UIInventoryItem.checkGreen;
			this.IconEquipped.gameObject.SetActive(inventoryItem.IsStatEquip);
		}
		if (this.IconCostume != null)
		{
			this.IconCostume.gameObject.SetActive(inventoryItem.IsCosmeticEquip);
			this.IconCostume.spriteName = ItemIcons.GetCosmeticIconBySlot(inventoryItem.EquipSlot);
		}
	}

	// Token: 0x06002DBA RID: 11706 RVA: 0x00123044 File Offset: 0x00121244
	private void ShowNotif(InventoryItem inventoryItem)
	{
		if (this.IconNew != null)
		{
			this.IconNew.gameObject.SetActive(inventoryItem.IsNew);
		}
	}

	// Token: 0x06002DBB RID: 11707 RVA: 0x0012306C File Offset: 0x0012126C
	private void ShowModifier(InventoryItem inventoryItem)
	{
		if (inventoryItem.modifier != null && inventoryItem.IsEquipType && !inventoryItem.IsCosmetic && inventoryItem.modifier.rarity >= ItemModifier.ModifierRarity.uncommon)
		{
			this.hasModifier = true;
			this.modifierRarity = (int)inventoryItem.modifier.rarity;
		}
		if (!this.hasModifier || !inventoryItem.HasStats)
		{
			this.ModifierSprite.gameObject.SetActive(false);
			this.ModifierLabel.gameObject.SetActive(false);
			this.InfoLabel.gameObject.SetActive(true);
			this.InfoLabel.text = inventoryItem.GetTagline(true);
			return;
		}
		this.ModifierLabel.text = inventoryItem.GetTagline(true);
		this.ModifierSprite.spriteName = UIItem.setModifierIcon(this.modifierRarity);
		this.ModifierSprite.gameObject.SetActive(true);
		this.ModifierLabel.gameObject.SetActive(true);
		this.InfoLabel.gameObject.SetActive(false);
	}

	// Token: 0x04002B99 RID: 11161
	public static Color32 checkGreen = new Color32(0, 118, 0, byte.MaxValue);

	// Token: 0x04002B9A RID: 11162
	public static Color32 checkGray = new Color32(118, 118, 118, byte.MaxValue);

	// Token: 0x04002B9B RID: 11163
	public UISprite IconEquipped;

	// Token: 0x04002B9C RID: 11164
	public UISprite IconCostume;

	// Token: 0x04002B9D RID: 11165
	public UISprite IconNew;

	// Token: 0x04002B9E RID: 11166
	public UIEmptySlot EmptySlot;

	// Token: 0x04002B9F RID: 11167
	public GameObject InvItemParent;
}
