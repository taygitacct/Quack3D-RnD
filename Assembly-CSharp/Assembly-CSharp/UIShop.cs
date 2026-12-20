using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x020006D0 RID: 1744
public class UIShop : UIMenuWindow
{
	// Token: 0x060032B4 RID: 12980 RVA: 0x00165290 File Offset: 0x00163490
	public static void LoadShop(int shopID, ShopType shopType = ShopType.Shop, int tokenID = 0)
	{
		UIShop.ShopID = shopID;
		UIShop.ShopType = shopType;
		UIShop.TokenID = tokenID;
		if (Shops.Get(UIShop.ShopID, shopType) != null)
		{
			UIShop.Load(Shops.Get(UIShop.ShopID, shopType));
			return;
		}
		Game.Instance.SendShopLoadRequest(shopID, shopType);
		Game.Instance.ShopLoaded += UIShop.ShopDataLoaded;
	}

	// Token: 0x060032B5 RID: 12981 RVA: 0x001652EF File Offset: 0x001634EF
	public static void ShopDataLoaded(Shop shop, string message)
	{
		Game.Instance.ShopLoaded -= UIShop.ShopDataLoaded;
		if (shop != null)
		{
			UIShop.Load(shop);
			return;
		}
		UIShop.ShopID = 0;
		MessageBox.Show("Restricted Access", message, null);
	}

	// Token: 0x060032B6 RID: 12982 RVA: 0x00165324 File Offset: 0x00163524
	private static void Load(Shop shop)
	{
		if (UIShop.instance == null)
		{
			UIShop.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Shop"), UIManager.Instance.transform).GetComponent<UIShop>();
			UIShop.instance.Init();
		}
		UIShop.instance.LoadShop(shop);
	}

	// Token: 0x060032B7 RID: 12983 RVA: 0x00165378 File Offset: 0x00163578
	private void LoadShop(Shop shop)
	{
		this.lblTitle.text = shop.Name;
		this.shopName = shop.Name;
		this.shop = shop;
		this.shopitems = (from p in shop.Items
		where p.IsVisibleInStore()
		select p).Cast<Item>();
		this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		this.curitems = this.shopitems;
		this.refresh();
		this.uiShopItemDetail.Visible = false;
	}

	// Token: 0x060032B8 RID: 12984 RVA: 0x0016543A File Offset: 0x0016363A
	public static void DeselectItem()
	{
		if (UIShop.instance != null && UIShop.instance.selectedItem != null)
		{
			UIShop.instance.selectedItem.Selected = false;
			UIShop.instance.selectedItem = null;
		}
	}

	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x060032B9 RID: 12985 RVA: 0x00165476 File Offset: 0x00163676
	// (set) Token: 0x060032BA RID: 12986 RVA: 0x00165480 File Offset: 0x00163680
	private UIShop.ShopMode Mode
	{
		get
		{
			return this.mode;
		}
		set
		{
			if (value != this.mode)
			{
				this.mode = value;
				if (this.selectedItem != null)
				{
					this.selectedItem.Selected = false;
				}
				if (this.mode == UIShop.ShopMode.Buy)
				{
					this.lblTitle.text = this.shopName;
					this.curitems = this.shopitems;
				}
				else
				{
					this.lblTitle.text = "Sell";
					this.curitems = this.InventoryItems;
				}
				this.refresh();
			}
		}
	}

	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x060032BB RID: 12987 RVA: 0x00165500 File Offset: 0x00163700
	public List<Item> InventoryItems
	{
		get
		{
			return (from p in Session.MyPlayerData.items
			where p.IsRemovable
			orderby p.CharItemID descending
			select p).Cast<Item>().ToList<Item>();
		}
	}

	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x060032BC RID: 12988 RVA: 0x00165569 File Offset: 0x00163769
	private bool IsCollection
	{
		get
		{
			return this.shop.CollectionBadgeID > 0;
		}
	}

	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x060032BD RID: 12989 RVA: 0x0016557C File Offset: 0x0016377C
	private bool CanBuyCollection
	{
		get
		{
			return this.IsCollection && (this.shop.CollectionEndDate == null || this.shop.CollectionEndDate > GameTime.ServerTime);
		}
	}

	// Token: 0x060032BE RID: 12990 RVA: 0x001655D4 File Offset: 0x001637D4
	protected override void Init()
	{
		base.Init();
		this.defaultShopHeight = this.BackgroundSprite.height;
		this.collectionShopHeight = this.BackgroundSprite.height - 82;
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIShopItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		UIEventListener uieventListener = UIEventListener.Get(this.BuyCollectionButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBuyCollectionClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnBuy.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBuyClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnSell.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSellClick));
		if (UIShop.TokenID == 0)
		{
			this.lblGold.transform.parent.gameObject.SetActive(true);
			this.LabelTokenQty.transform.parent.gameObject.SetActive(false);
		}
		else
		{
			this.lblGold.transform.parent.gameObject.SetActive(false);
			this.LabelTokenQty.transform.parent.gameObject.SetActive(true);
			this.LabelTokenQty.parent.GetComponent<UIItemTooltip>().SetItem(Items.Get(UIShop.TokenID));
			this.UpdateTokenQty();
		}
		Session.MyPlayerData.ItemAdded += this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved += this.OnItemRemoved;
		Session.MyPlayerData.ItemUpdated += this.OnItemUpdated;
		Session.MyPlayerData.BitFlagUpdated += this.OnBitFlagUpdated;
		this.uiShopItemDetail.Visible = false;
	}

	// Token: 0x060032BF RID: 12991 RVA: 0x001657DC File Offset: 0x001639DC
	private void UpdateTokenQty()
	{
		this.LabelTokenQty.text = (from x in Session.MyPlayerData.items
		where x.ID == UIShop.TokenID
		select x).Sum((InventoryItem x) => x.Qty).ToString();
	}

	// Token: 0x060032C0 RID: 12992 RVA: 0x00165850 File Offset: 0x00163A50
	protected void OnBuyCollectionClick(GameObject go)
	{
		Badge badge = Badges.Get(this.shop.CollectionBadgeID);
		ConfirmationSpend.Show("Buy Bundle", string.Concat(new string[]
		{
			"Buy this Bundle - '",
			this.shop.Name,
			"'? Permanently unlock every item in the Bundle and get the Title '",
			badge.Title,
			"'!\n\nYou can access all of your Bundles in the Shops menu."
		}), "gems", this.shop.CollectionPrice, "Buy Bundle", delegate(bool confirm)
		{
			if (confirm)
			{
				AEC.getInstance().sendRequest(new RequestBuyCollection(this.shop.ID));
			}
		}, this.IsCollection);
	}

	// Token: 0x060032C1 RID: 12993 RVA: 0x001658D9 File Offset: 0x00163AD9
	protected void OnBuyClick(GameObject go)
	{
		this.Mode = UIShop.ShopMode.Buy;
	}

	// Token: 0x060032C2 RID: 12994 RVA: 0x001658E2 File Offset: 0x00163AE2
	protected void OnSellClick(GameObject go)
	{
		this.Mode = UIShop.ShopMode.Sell;
	}

	// Token: 0x060032C3 RID: 12995 RVA: 0x001658EC File Offset: 0x00163AEC
	private void OnBitFlagUpdated(string name, byte index, bool value)
	{
		if (this.IsCollection && value)
		{
			Badge badge = Badges.Get(this.shop.CollectionBadgeID);
			if (badge == null || badge.BitFlagIndex != (int)index || badge.BitFlagName != name)
			{
				return;
			}
			this.ShowCollectionAsPurchased();
			this.refresh();
		}
	}

	// Token: 0x060032C4 RID: 12996 RVA: 0x0016593C File Offset: 0x00163B3C
	private void ShowCollectionAsPurchased()
	{
		if (!this.IsCollection || this.isCollectionPurchased)
		{
			return;
		}
		this.isCollectionPurchased = true;
		this.BuyCollectionButton.isEnabled = false;
		this.PurchasedLabel.gameObject.SetActive(true);
		this.CollectionPriceGroup.gameObject.SetActive(false);
		foreach (Item item in this.curitems)
		{
			ShopItem shopItem = (ShopItem)item;
			shopItem.Cost = 0;
			shopItem.TokenQty = 0;
		}
	}

	// Token: 0x060032C5 RID: 12997 RVA: 0x001659DC File Offset: 0x00163BDC
	private void OnItemAdded(InventoryItem iItem)
	{
		if (this.Mode == UIShop.ShopMode.Sell)
		{
			this.curitems = this.InventoryItems;
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIShopItem component = gameObject.GetComponent<UIShopItem>();
			component.Init(iItem);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
			this.container.GetComponent<UIGrid>().Reposition();
		}
		this.UpdateTokenQty();
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x00165A64 File Offset: 0x00163C64
	private void OnItemRemoved(InventoryItem iItem)
	{
		if (this.Mode == UIShop.ShopMode.Sell)
		{
			if (iItem == this.uiShopItemDetail.item)
			{
				this.uiShopItemDetail.Close();
			}
			this.curitems = this.InventoryItems;
			for (int i = this.itemGOs.Count - 1; i >= 0; i--)
			{
				UIShopItem uishopItem = this.itemGOs[i];
				if (uishopItem.Item == iItem)
				{
					if (this.selectedItem == uishopItem)
					{
						this.selectedItem.Selected = false;
					}
					uishopItem.gameObject.transform.SetAsLastSibling();
					this.itemGOpool.Release(uishopItem.gameObject);
					uishopItem.Clicked -= this.OnItemClicked;
					this.itemGOs.RemoveAt(i);
					break;
				}
			}
			this.container.GetComponent<UIGrid>().Reposition();
			this.container.parent.GetComponent<UIScrollView>().InvalidateBounds();
			this.container.parent.GetComponent<UIPanel>().SetDirty();
		}
		this.UpdateTokenQty();
	}

	// Token: 0x060032C7 RID: 12999 RVA: 0x00165B6C File Offset: 0x00163D6C
	private void OnItemUpdated(InventoryItem iItem)
	{
		if (this.Mode == UIShop.ShopMode.Sell)
		{
			for (int i = this.itemGOs.Count - 1; i >= 0; i--)
			{
				UIShopItem uishopItem = this.itemGOs[i];
				if (uishopItem.Item == iItem)
				{
					uishopItem.Init(iItem);
					break;
				}
			}
			this.container.GetComponent<UIGrid>().Reposition();
			this.container.parent.GetComponent<UIScrollView>().InvalidateBounds();
			this.container.parent.GetComponent<UIPanel>().SetDirty();
		}
		this.UpdateTokenQty();
	}

	// Token: 0x060032C8 RID: 13000 RVA: 0x00165BFC File Offset: 0x00163DFC
	private void updateCollectionCountdown()
	{
		TimeSpan timeSpan = this.shop.CollectionEndDate.Value.ToLocalTime() - DateTime.Now;
		TimeSpan timeSpan2 = new TimeSpan(timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
		this.CollectionEndDateLabel.text = "This collection ends in " + timeSpan2.ToString("g");
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x00165C70 File Offset: 0x00163E70
	private IEnumerator collectionUpdater()
	{
		while (this.CanBuyCollection)
		{
			DateTime t = this.shop.CollectionEndDate.Value.ToLocalTime();
			if (DateTime.Now.AddDays(1.0) > t)
			{
				this.updateCollectionCountdown();
			}
			yield return null;
		}
		this.refresh();
		yield break;
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x00165C7F File Offset: 0x00163E7F
	private void StartCollectionUpdater()
	{
		if (this.collectionUpdaterRoutine == null)
		{
			this.collectionUpdaterRoutine = base.StartCoroutine("collectionUpdater");
		}
	}

	// Token: 0x060032CB RID: 13003 RVA: 0x00165C9C File Offset: 0x00163E9C
	public void refresh()
	{
		if (this.IsCollection)
		{
			this.CollectionEndDateLabel.gameObject.SetActive(false);
			if (Session.MyPlayerData.HasBadgeID(this.shop.CollectionBadgeID))
			{
				this.BuyCollectionGroup.gameObject.SetActive(true);
				this.BackgroundSprite.height = this.collectionShopHeight;
				this.ShowCollectionAsPurchased();
			}
			else if (this.CanBuyCollection)
			{
				if (this.shop.CollectionEndDate != null)
				{
					DateTime t = this.shop.CollectionEndDate.Value.ToLocalTime();
					if (DateTime.Now.AddDays(1.0) > t)
					{
						this.updateCollectionCountdown();
					}
					else
					{
						this.CollectionEndDateLabel.text = "This collection ends on " + t.ToString("m");
					}
					this.CollectionEndDateLabel.gameObject.SetActive(true);
					this.StartCollectionUpdater();
				}
				this.BuyCollectionGroup.gameObject.SetActive(true);
				this.BackgroundSprite.height = this.collectionShopHeight;
				this.CollectionPriceLabel.text = this.shop.CollectionPrice.ToString("n0");
			}
			else
			{
				this.BuyCollectionGroup.gameObject.SetActive(false);
				this.BackgroundSprite.height = this.defaultShopHeight;
			}
		}
		else
		{
			this.BuyCollectionGroup.gameObject.SetActive(false);
			this.BackgroundSprite.height = this.defaultShopHeight;
		}
		foreach (UIShopItem uishopItem in this.itemGOs)
		{
			uishopItem.gameObject.SetActive(false);
			uishopItem.gameObject.transform.SetAsLastSibling();
			uishopItem.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		IEnumerable<Item> enumerable = from x in this.curitems
		where x.Type != ItemType.Map
		select x;
		if (this.mode == UIShop.ShopMode.Sell)
		{
			enumerable = from x in this.curitems
			where x.Type != ItemType.Map
			select x;
		}
		else
		{
			enumerable = this.curitems;
		}
		foreach (Item item in enumerable)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIShopItem component = gameObject.GetComponent<UIShopItem>();
			component.Init(item);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		if (this.uiShopItemDetail.Visible)
		{
			this.ShowDetail(this.selectedItem.Item);
		}
	}

	// Token: 0x060032CC RID: 13004 RVA: 0x00165FD4 File Offset: 0x001641D4
	private void OnItemClicked(UIItem si)
	{
		if (this.selectedItem != null)
		{
			if (this.selectedItem == si)
			{
				if (!this.uiShopItemDetail.Visible)
				{
					this.ShowDetail(this.selectedItem.Item);
					return;
				}
				if (si.Item.HasPreview)
				{
					UIPreview.Show(this.selectedItem.Item);
				}
				return;
			}
			else
			{
				this.selectedItem.Selected = false;
			}
		}
		this.selectedItem = (si as UIShopItem);
		this.selectedItem.Selected = true;
		this.ShowDetail(this.selectedItem.Item);
	}

	// Token: 0x060032CD RID: 13005 RVA: 0x0016606F File Offset: 0x0016426F
	private void ShowDetail(Item item)
	{
		if (this.Mode == UIShop.ShopMode.Buy)
		{
			this.uiShopItemDetail.LoadBuyItem((ShopItem)item, this.shop, UIShop.ShopType, UIShop.TokenID);
			return;
		}
		this.uiShopItemDetail.LoadSellItem((InventoryItem)item);
	}

	// Token: 0x060032CE RID: 13006 RVA: 0x001660AC File Offset: 0x001642AC
	protected override void Destroy()
	{
		UIShop.ShopID = 0;
		UIShop.TokenID = 0;
		UIShop.ShopType = ShopType.Shop;
		Session.MyPlayerData.ItemAdded -= this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved -= this.OnItemRemoved;
		Session.MyPlayerData.ItemUpdated -= this.OnItemUpdated;
		Session.MyPlayerData.BitFlagUpdated -= this.OnBitFlagUpdated;
		base.Destroy();
	}

	// Token: 0x040030A3 RID: 12451
	private UIShop.ShopMode mode;

	// Token: 0x040030A4 RID: 12452
	private static UIShop instance;

	// Token: 0x040030A5 RID: 12453
	public UIButton btnBuy;

	// Token: 0x040030A6 RID: 12454
	public UIButton btnSell;

	// Token: 0x040030A7 RID: 12455
	public UILabel lblTitle;

	// Token: 0x040030A8 RID: 12456
	public UILabel LabelTokenQty;

	// Token: 0x040030A9 RID: 12457
	private static int ShopID;

	// Token: 0x040030AA RID: 12458
	private static ShopType ShopType;

	// Token: 0x040030AB RID: 12459
	private static int TokenID;

	// Token: 0x040030AC RID: 12460
	public IEnumerable<Item> shopitems;

	// Token: 0x040030AD RID: 12461
	public IEnumerable<Item> curitems;

	// Token: 0x040030AE RID: 12462
	public GameObject itemGOprefab;

	// Token: 0x040030AF RID: 12463
	private Transform container;

	// Token: 0x040030B0 RID: 12464
	private List<UIShopItem> itemGOs;

	// Token: 0x040030B1 RID: 12465
	private UIShopItem selectedItem;

	// Token: 0x040030B2 RID: 12466
	private string shopName;

	// Token: 0x040030B3 RID: 12467
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x040030B4 RID: 12468
	private Shop shop;

	// Token: 0x040030B5 RID: 12469
	public UIShopItemDetail uiShopItemDetail;

	// Token: 0x040030B6 RID: 12470
	public UISprite BackgroundSprite;

	// Token: 0x040030B7 RID: 12471
	public GameObject BuyCollectionGroup;

	// Token: 0x040030B8 RID: 12472
	public UIButton BuyCollectionButton;

	// Token: 0x040030B9 RID: 12473
	public UILabel CollectionPriceLabel;

	// Token: 0x040030BA RID: 12474
	public GameObject CollectionPriceGroup;

	// Token: 0x040030BB RID: 12475
	public UILabel PurchasedLabel;

	// Token: 0x040030BC RID: 12476
	public UILabel CollectionEndDateLabel;

	// Token: 0x040030BD RID: 12477
	private int defaultShopHeight;

	// Token: 0x040030BE RID: 12478
	private int collectionShopHeight;

	// Token: 0x040030BF RID: 12479
	private bool isCollectionPurchased;

	// Token: 0x040030C0 RID: 12480
	private Coroutine collectionUpdaterRoutine;

	// Token: 0x02000DC2 RID: 3522
	private enum ShopMode
	{
		// Token: 0x040051FB RID: 20987
		Buy,
		// Token: 0x040051FC RID: 20988
		Sell
	}
}
