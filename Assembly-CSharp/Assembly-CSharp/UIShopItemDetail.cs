using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.NetworkClient.CommClasses;
using StatCurves;
using UnityEngine;

// Token: 0x020006D2 RID: 1746
public class UIShopItemDetail : MonoBehaviour
{
	// Token: 0x060032D5 RID: 13013 RVA: 0x001662E4 File Offset: 0x001644E4
	public void LoadBuyItem(ShopItem item, Shop shop, ShopType shopType, int tokenID)
	{
		this.Visible = true;
		this.shop = shop;
		this.ShopType = shopType;
		this.item = item;
		this.mode = UIShopItemDetail.Mode.Buy;
		if (!item.IsAvailable() && !string.IsNullOrEmpty(item.GetLockInfo()))
		{
			this.lblRequirement.text = item.GetLockInfo();
			this.lblRequirement.gameObject.SetActive(true);
		}
		else
		{
			this.lblRequirement.gameObject.SetActive(false);
		}
		this.lblName.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		this.lblAction.text = this.mode.ToString();
		this.Icon.spriteName = item.Icon;
		this.SprGuardian.gameObject.SetActive(item.IsGuardian);
		this.lblLevel.text = item.GetTagline(false);
		this.lblStats.gameObject.SetActive(item.HasStats);
		this.lblStats.text = Session.MyPlayerData.GetComparisonStatText(item);
		if (item.HasStats)
		{
			this.InfusionParent.SetActive(true);
			this.lblInfusionCap.text = "0/" + item.DisplayTimesInfusable.ToString();
		}
		else
		{
			this.InfusionParent.SetActive(false);
		}
		this.lblDesc.text = item.GetDescription();
		if (item.GetCombatPower() > 0)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = item.GetCombatPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else if (item.GetTradeSkillPower() > 0)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = item.GetTradeSkillPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else
		{
			this.PowerParent.SetActive(false);
		}
		if (item.TokenID > 0)
		{
			Item item2 = Items.Get(item.TokenID);
			this.SprBalanceIcon.spriteName = (this.IconCurrency.spriteName = ((item2 == null) ? "" : item2.Icon));
			if (this.IconCurrencyFg != null)
			{
				this.IconCurrencyFg.gameObject.SetActive(!string.IsNullOrEmpty(item2.IconFg));
				this.IconCurrencyFg.spriteName = item2.IconFg;
			}
			if (this.SprBalanceIconFg != null)
			{
				this.SprBalanceIconFg.gameObject.SetActive(!string.IsNullOrEmpty(item2.IconFg));
				this.SprBalanceIconFg.spriteName = item2.IconFg;
			}
			this.CostItemTooltip.SetItem(item2);
			this.lblPrice.text = (item.IsLootBoxItem ? item.TokenQty.ToString() : (item.TokenQty.ToString() + " " + Items.Get(item.TokenID).Name));
			if (shop.IsUnboughtCollection)
			{
				this.lblAction.text = ((item.TokenQty <= 0) ? "Get" : "Buy Individual");
			}
			else
			{
				this.lblAction.text = ((item.TokenQty <= 0) ? "Get" : "Buy");
			}
			this.lblBalance.text = (from x in Session.MyPlayerData.items
			where x.ID == item.TokenID
			select x).Sum((InventoryItem x) => x.Qty).ToString();
		}
		else
		{
			this.IconCurrency.spriteName = (item.IsMC ? "DragonGem" : "Coin");
			this.IconCurrencyFg.gameObject.SetActive(false);
			this.CostItemTooltip.SetItem(null);
			this.lblPrice.text = item.Cost.ToString();
			if (shop.IsUnboughtCollection)
			{
				this.lblAction.text = ((item.Cost <= 0) ? "Get" : "Buy Individual");
			}
			else
			{
				this.lblAction.text = ((item.Cost <= 0) ? "Get" : "Buy");
			}
		}
		this.goBalance.SetActive(item.TokenID != tokenID);
		this.IconCurrency.UpdateAnchors();
		this.btnPreview.isEnabled = item.HasPreview;
		this.table.Reposition();
	}

	// Token: 0x060032D6 RID: 13014 RVA: 0x0016682C File Offset: 0x00164A2C
	public void LoadSellItem(InventoryItem item)
	{
		this.Visible = true;
		this.item = item;
		this.mode = UIShopItemDetail.Mode.Sell;
		this.lblRequirement.gameObject.SetActive(false);
		this.lblName.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		this.lblAction.text = this.mode.ToString();
		this.Icon.spriteName = item.Icon;
		this.SprGuardian.gameObject.SetActive(item.IsGuardian);
		this.lblPrice.text = item.SellPrice.ToString();
		this.lblLevel.text = item.GetTagline(false);
		this.lblStats.gameObject.SetActive(item.HasStats);
		this.lblStats.text = Session.MyPlayerData.GetComparisonStatText(item);
		this.lblDesc.text = item.GetDescription();
		if (item.GetCombatPower() > 0)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = item.GetCombatPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else if (item.GetTradeSkillPower() > 0)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = item.GetTradeSkillPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else
		{
			this.PowerParent.SetActive(false);
		}
		this.IconCurrency.spriteName = "Coin";
		this.IconCurrencyFg.gameObject.SetActive(false);
		this.CostItemTooltip.SetItem(null);
		this.goBalance.SetActive(false);
		this.IconCurrency.UpdateAnchors();
		this.btnPreview.isEnabled = item.HasPreview;
		this.table.Reposition();
	}

	// Token: 0x060032D7 RID: 13015 RVA: 0x00166A2C File Offset: 0x00164C2C
	public void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnAction.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		Session.MyPlayerData.ItemAdded += this.OnItemUpdated;
		Session.MyPlayerData.ItemRemoved += this.OnItemUpdated;
		Session.MyPlayerData.ItemUpdated += this.OnItemUpdated;
	}

	// Token: 0x060032D8 RID: 13016 RVA: 0x00166AE0 File Offset: 0x00164CE0
	public void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnAction.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ItemAdded -= this.OnItemUpdated;
			Session.MyPlayerData.ItemRemoved -= this.OnItemUpdated;
			Session.MyPlayerData.ItemUpdated -= this.OnItemUpdated;
		}
	}

	// Token: 0x060032D9 RID: 13017 RVA: 0x00166B9C File Offset: 0x00164D9C
	private void OnItemUpdated(InventoryItem invItem)
	{
		if (this.mode == UIShopItemDetail.Mode.Buy)
		{
			ShopItem shopItem = this.item as ShopItem;
			if (shopItem.TokenID == invItem.ID)
			{
				Items.Get(shopItem.TokenID);
				this.lblBalance.text = (from x in Session.MyPlayerData.items
				where x.ID == shopItem.TokenID
				select x).Sum((InventoryItem x) => x.Qty).ToString();
			}
		}
	}

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x060032DA RID: 13018 RVA: 0x00166C41 File Offset: 0x00164E41
	// (set) Token: 0x060032DB RID: 13019 RVA: 0x00166C49 File Offset: 0x00164E49
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x060032DC RID: 13020 RVA: 0x00166C6C File Offset: 0x00164E6C
	public void Close()
	{
		this.Visible = false;
		UIShop.DeselectItem();
	}

	// Token: 0x060032DD RID: 13021 RVA: 0x00166C7A File Offset: 0x00164E7A
	public virtual void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x060032DE RID: 13022 RVA: 0x00166C84 File Offset: 0x00164E84
	private void OnBtnActionClick(GameObject go)
	{
		if (this.mode != UIShopItemDetail.Mode.Buy)
		{
			if (this.mode == UIShopItemDetail.Mode.Sell)
			{
				if (((InventoryItem)this.item).IsEquipped)
				{
					Notification.ShowText("Item is currently equipped.", 3f);
					return;
				}
				if (!this.item.IsRemovable)
				{
					Notification.ShowText("Item cannot be sold.", 3f);
					return;
				}
				if (this.item.IsLootBoxItem)
				{
					Confirmation.Show("Confirm", string.Concat(new string[]
					{
						"Item cannot be sold. Would you like to convert [",
						this.item.RarityColor,
						"]'",
						this.item.Name,
						"'[-] into ",
						Item.GetLootBoxItemTokenSellPrice(this.item.Rarity).ToString(),
						" Treasure Shards instead?"
					}), new Action<bool>(this.ConfirmationDust), false, true, false);
					return;
				}
				if (this.item.Qty > 1)
				{
					ConfirmationSlider.ConfirmSell((InventoryItem)this.item, ConfirmationSlider.ActionType.Sell, new Action<bool, int>(this.ConfirmationCallbackStackSell));
					return;
				}
				ConfirmationSpend.Show("Confirm", string.Concat(new string[]
				{
					"Sell '",
					this.item.Name,
					"' for ",
					((InventoryItem)this.item).SellPrice.ToString(),
					" Gold?"
				}), "Gold", ((InventoryItem)this.item).SellPrice, "Sell", new Action<bool>(this.ConfirmationCallback), false);
			}
			return;
		}
		ShopItem shopItem = this.item as ShopItem;
		if (!this.CheckForBuyError(shopItem) || shopItem == null)
		{
			return;
		}
		string text = "";
		if (!Session.MyPlayerData.HasClassUsingWeaponSlot(shopItem.EquipSlot))
		{
			text += "\n[930000]NOTE: You have not unlocked any classes that can equip this weapon as a cosmetic.[-]";
		}
		if (this.shop.IsUnboughtCollection)
		{
			text += "\n[930000]NOTE: Are you sure you would like to buy this item individually? It can also be obtained by purchasing this collection.[-]";
		}
		if (shopItem.MaxStack > 1)
		{
			ConfirmationSlider.ConfirmBuy(shopItem, ConfirmationSlider.ActionType.Buy, new Action<bool, int>(this.ConfirmationCallbackStackBuy), text);
			return;
		}
		if (shopItem.CurrencyCost > 0)
		{
			ConfirmationSpend.ConfirmBuy(shopItem, new Action<bool>(this.ConfirmationCallback), text, false);
			return;
		}
		Game.Instance.SendBuyRequest(this.shop.ID, shopItem.ShopItemID, shopItem.Qty, this.ShopType);
	}

	// Token: 0x060032DF RID: 13023 RVA: 0x00166ED4 File Offset: 0x001650D4
	private bool CheckForBuyError(ShopItem shopItem)
	{
		string text = shopItem.GetLockInfo();
		if (string.IsNullOrEmpty(text))
		{
			text = "You do not meet this item's requirements";
		}
		if (!Session.MyPlayerData.CheckBitFlag(shopItem.BitFlagName, shopItem.BitFlagIndex) && Products.ProductPackages.Values.Any((ProductDetail p) => p.BitFlagName == shopItem.BitFlagName && p.BitFlagIndex == (int)shopItem.BitFlagIndex))
		{
			Confirmation.Show("Item Locked", text, new Action<bool>(this.ConfirmationCallbackBuyMC), false, true, false);
			return false;
		}
		if (!shopItem.IsAvailable())
		{
			MessageBox.Show("Item Locked", text, null);
			return false;
		}
		if (shopItem.IsGuardian && !Session.MyPlayerData.IsGuardian())
		{
			Confirmation.Show("Guardian Only", "You need to be a Guardian to use this item, would you like to become a Guardian?", delegate(bool b)
			{
				if (b)
				{
					UIIAPStore.Show(false);
				}
			}, false, true, false);
			return false;
		}
		if (!Session.MyPlayerData.HasRoomInInventory(shopItem))
		{
			Notification.ShowText("Inventory is full", 3f);
			return false;
		}
		Func<InventoryItem, bool> <>9__3;
		if (shopItem.IsUnique && Session.MyPlayerData.allItems.Values.Any(delegate(List<InventoryItem> x)
		{
			Func<InventoryItem, bool> predicate;
			if ((predicate = <>9__3) == null)
			{
				predicate = (<>9__3 = ((InventoryItem y) => y.ID == shopItem.ID && y.BankID > 0));
			}
			return x.Any(predicate);
		}))
		{
			Notification.ShowText("Item already in your bank. Cannot have multiple of this item.", 3f);
			return false;
		}
		if (shopItem.IsUnique && Session.MyPlayerData.HasMaxOfUniqueItem(shopItem))
		{
			if (shopItem.MaxStack == 1)
			{
				Notification.ShowText("Cannot have multiple of this item", 3f);
			}
			else
			{
				Notification.ShowText("Cannot have multiple stacks of this item", 3f);
			}
			return false;
		}
		if (shopItem.TokenID > 0 && Session.MyPlayerData.GetItemCount(shopItem.TokenID) < shopItem.TokenQty)
		{
			if (this.shop.CollectionBadgeID == 0 || !Session.MyPlayerData.HasBadgeID(this.shop.CollectionBadgeID))
			{
				Notification.ShowText("Insufficient funds", 3f);
				return false;
			}
		}
		else if (shopItem.TokenID <= 0 && !shopItem.IsMC && Session.MyPlayerData.Gold < shopItem.Cost * shopItem.Qty)
		{
			if (this.shop.CollectionBadgeID == 0 || !Session.MyPlayerData.HasBadgeID(this.shop.CollectionBadgeID))
			{
				Notification.ShowText("Insufficient gold", 3f);
				return false;
			}
		}
		else if (shopItem.TokenID <= 0 && shopItem.IsMC && Session.MyPlayerData.MC < shopItem.Cost * shopItem.Qty && (this.shop.CollectionBadgeID == 0 || !Session.MyPlayerData.HasBadgeID(this.shop.CollectionBadgeID)))
		{
			Confirmation.Show("Insufficient Funds", "You do not have enough Dragon Crystals to purchase the item. Would you like to buy Dragon Crystals?", new Action<bool>(this.ConfirmationCallbackBuyMC), false, true, false);
			return false;
		}
		return true;
	}

	// Token: 0x060032E0 RID: 13024 RVA: 0x001671E0 File Offset: 0x001653E0
	private void ConfirmationCallback(bool confirm)
	{
		if (confirm)
		{
			if (this.mode == UIShopItemDetail.Mode.Buy)
			{
				Game.Instance.SendBuyRequest(this.shop.ID, (this.item as ShopItem).ShopItemID, this.item.Qty, this.ShopType);
				return;
			}
			if (this.mode == UIShopItemDetail.Mode.Sell)
			{
				Game.Instance.SendSellRequest(((InventoryItem)this.item).CharItemID, 1);
				this.Close();
			}
		}
	}

	// Token: 0x060032E1 RID: 13025 RVA: 0x00167259 File Offset: 0x00165459
	private void ConfirmationDust(bool confirm)
	{
		if (confirm)
		{
			Game.Instance.SendItemDustRequest(((InventoryItem)this.item).CharItemID);
			this.Close();
		}
	}

	// Token: 0x060032E2 RID: 13026 RVA: 0x00167280 File Offset: 0x00165480
	private void ConfirmationCallbackMulti(bool confirm)
	{
		if (confirm)
		{
			Game.Instance.SendSellRequest(((InventoryItem)this.item).CharItemID, 1);
			this.Close();
			return;
		}
		Game.Instance.SendSellRequest(((InventoryItem)this.item).CharItemID, this.item.Qty);
	}

	// Token: 0x060032E3 RID: 13027 RVA: 0x001672D7 File Offset: 0x001654D7
	private void ConfirmationCallbackStackSell(bool confirm, int qty)
	{
		if (confirm && qty > 0)
		{
			Game.Instance.SendSellRequest(((InventoryItem)this.item).CharItemID, qty);
			this.Close();
		}
	}

	// Token: 0x060032E4 RID: 13028 RVA: 0x00167301 File Offset: 0x00165501
	private void ConfirmationCallbackStackBuy(bool confirm, int qty)
	{
		if (confirm && qty > 0)
		{
			Game.Instance.SendBuyRequest(this.shop.ID, (this.item as ShopItem).ShopItemID, qty, this.ShopType);
			this.Close();
		}
	}

	// Token: 0x060032E5 RID: 13029 RVA: 0x0016733C File Offset: 0x0016553C
	private void ConfirmationCallbackBuyMC(bool confirm)
	{
		if (confirm)
		{
			UIIAPStore.Show(false);
		}
	}

	// Token: 0x060032E6 RID: 13030 RVA: 0x00167347 File Offset: 0x00165547
	public void OnPreviewClick()
	{
		if (this.item.Type == ItemType.Map)
		{
			Confirmation.Show("Join Preview Map?", "You will be taken to a preview of this map, are you sure you'd like to join?", delegate(bool ok)
			{
				if (ok)
				{
					AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.MapPreview, 0, this.item.ID, 0, 0));
				}
			}, false, true, false);
			return;
		}
		UIPreview.Show(this.item);
	}

	// Token: 0x040030C7 RID: 12487
	public UIButton btnClose;

	// Token: 0x040030C8 RID: 12488
	public UIButton btnAction;

	// Token: 0x040030C9 RID: 12489
	public UIButton btnPreview;

	// Token: 0x040030CA RID: 12490
	public UILabel lblName;

	// Token: 0x040030CB RID: 12491
	public UILabel lblAction;

	// Token: 0x040030CC RID: 12492
	public UILabel lblPrice;

	// Token: 0x040030CD RID: 12493
	public UILabel lblLevel;

	// Token: 0x040030CE RID: 12494
	public UILabel lblStats;

	// Token: 0x040030CF RID: 12495
	public UILabel lblDesc;

	// Token: 0x040030D0 RID: 12496
	public UILabel lblRequirement;

	// Token: 0x040030D1 RID: 12497
	public UILabel lblBalance;

	// Token: 0x040030D2 RID: 12498
	public UILabel lblPowerNumeric;

	// Token: 0x040030D3 RID: 12499
	public UILabel lblPowerText;

	// Token: 0x040030D4 RID: 12500
	public UILabel lblInfusionCap;

	// Token: 0x040030D5 RID: 12501
	public UISprite Icon;

	// Token: 0x040030D6 RID: 12502
	public UISprite IconCurrency;

	// Token: 0x040030D7 RID: 12503
	public UISprite IconCurrencyFg;

	// Token: 0x040030D8 RID: 12504
	public UISprite SprGuardian;

	// Token: 0x040030D9 RID: 12505
	public UISprite SprBalanceIcon;

	// Token: 0x040030DA RID: 12506
	public UISprite SprBalanceIconFg;

	// Token: 0x040030DB RID: 12507
	public UITable table;

	// Token: 0x040030DC RID: 12508
	public UIItemTooltip CostItemTooltip;

	// Token: 0x040030DD RID: 12509
	public GameObject goBalance;

	// Token: 0x040030DE RID: 12510
	public GameObject PowerParent;

	// Token: 0x040030DF RID: 12511
	public GameObject InfusionParent;

	// Token: 0x040030E0 RID: 12512
	private Shop shop;

	// Token: 0x040030E1 RID: 12513
	private ShopType ShopType;

	// Token: 0x040030E2 RID: 12514
	public Item item;

	// Token: 0x040030E3 RID: 12515
	private UIShopItemDetail.Mode mode;

	// Token: 0x040030E4 RID: 12516
	private bool visible = true;

	// Token: 0x02000DC5 RID: 3525
	private enum Mode
	{
		// Token: 0x04005209 RID: 21001
		Buy,
		// Token: 0x0400520A RID: 21002
		Sell
	}
}
