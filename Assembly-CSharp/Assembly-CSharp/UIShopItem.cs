using System;
using Assets.Scripts.Game;

// Token: 0x020006D1 RID: 1745
public class UIShopItem : UIItem
{
	// Token: 0x060032D1 RID: 13009 RVA: 0x00166150 File Offset: 0x00164350
	public override void Init(Item item)
	{
		base.Init(item);
		this.Lock.gameObject.SetActive(false);
		this.LabelCost.gameObject.SetActive(false);
		InventoryItem inventoryItem = item as InventoryItem;
		if (inventoryItem != null)
		{
			this.InitInventoryItem(inventoryItem);
			return;
		}
		ShopItem shopItem = item as ShopItem;
		if (shopItem == null)
		{
			return;
		}
		this.InitShopItem(shopItem);
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x001661AC File Offset: 0x001643AC
	private void InitInventoryItem(InventoryItem item)
	{
		if (this.IconEquipped != null)
		{
			this.IconEquipped.gameObject.SetActive(item.IsStatEquip);
		}
		if (this.IconCostume != null)
		{
			this.IconCostume.gameObject.SetActive(item.IsCosmeticEquip);
			this.IconCostume.spriteName = ItemIcons.GetCosmeticIconBySlot(item.EquipSlot);
		}
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x00166218 File Offset: 0x00164418
	private void InitShopItem(ShopItem item)
	{
		this.IconEquipped.gameObject.SetActive(false);
		this.IconCostume.gameObject.SetActive(false);
		if (!item.IsAvailable())
		{
			this.Lock.gameObject.SetActive(true);
			return;
		}
		this.LabelCost.text = item.CurrencyCost.ToString();
		this.SpriteCurrency.spriteName = item.CurrencyIcon;
		if (this.SpriteCurrencyFg != null)
		{
			this.SpriteCurrencyFg.gameObject.SetActive(!string.IsNullOrEmpty(item.CurrencyIconFg));
			this.SpriteCurrencyFg.spriteName = item.CurrencyIconFg;
		}
		this.LabelCost.gameObject.SetActive(true);
	}

	// Token: 0x040030C1 RID: 12481
	public UISprite Lock;

	// Token: 0x040030C2 RID: 12482
	public UISprite IconEquipped;

	// Token: 0x040030C3 RID: 12483
	public UISprite IconCostume;

	// Token: 0x040030C4 RID: 12484
	public UILabel LabelCost;

	// Token: 0x040030C5 RID: 12485
	public UISprite SpriteCurrency;

	// Token: 0x040030C6 RID: 12486
	public UISprite SpriteCurrencyFg;
}
