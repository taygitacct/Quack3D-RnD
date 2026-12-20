using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006A8 RID: 1704
public class UIMiniShop : UIMenuWindow
{
	// Token: 0x06002FD0 RID: 12240 RVA: 0x001477BC File Offset: 0x001459BC
	public static void LoadShop(int shopID, ShopType shopType = ShopType.Shop, int tokenID = 0)
	{
		if (UIMiniShop.ShopID != shopID || UIMiniShop.ShopType != shopType)
		{
			UIMiniShop.ShopID = shopID;
			UIMiniShop.ShopType = shopType;
			UIMiniShop.TokenID = tokenID;
			if (Shops.Get(UIMiniShop.ShopID, shopType) != null)
			{
				UIMiniShop.Load(Shops.Get(UIMiniShop.ShopID, shopType));
				return;
			}
			Game.Instance.SendShopLoadRequest(shopID, shopType);
			Game.Instance.ShopLoaded += UIMiniShop.ShopDataLoaded;
		}
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x0014782B File Offset: 0x00145A2B
	public static void TogglePotionShop()
	{
		if (UIMiniShop.instance == null)
		{
			UIMiniShop.LoadShop(12, ShopType.Shop, 0);
			return;
		}
		UIMiniShop.instance.Close();
	}

	// Token: 0x06002FD2 RID: 12242 RVA: 0x0014784E File Offset: 0x00145A4E
	public static void ShopDataLoaded(Shop shop, string message)
	{
		Game.Instance.ShopLoaded -= UIMiniShop.ShopDataLoaded;
		if (shop != null)
		{
			UIMiniShop.Load(shop);
			return;
		}
		UIMiniShop.ShopID = 0;
		MessageBox.Show("Restricted Access", message, null);
	}

	// Token: 0x06002FD3 RID: 12243 RVA: 0x00147884 File Offset: 0x00145A84
	private static void Load(Shop shop)
	{
		if (UIMiniShop.instance == null)
		{
			UIMiniShop.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/ShopMini"), UIManager.Instance.transform).GetComponent<UIMiniShop>();
			UIMiniShop.instance.Init();
		}
		UIMiniShop.shop = shop;
		UIMiniShop.instance.LoadShop(shop);
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x001478DC File Offset: 0x00145ADC
	private void LoadShop(Shop shop)
	{
		this.lblTitle.text = shop.Name;
		this.shopitems = (from p in shop.Items
		where p.IsVisibleInStore()
		select p).Cast<Item>().ToList<Item>();
		this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		this.refresh();
		this.uiShopItemDetail.Visible = false;
	}

	// Token: 0x06002FD5 RID: 12245 RVA: 0x00147984 File Offset: 0x00145B84
	protected override void Init()
	{
		base.Init();
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIShopItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		this.uiShopItemDetail.Visible = false;
		if (UIMiniShop.TokenID == 0)
		{
			this.lblGold.transform.parent.gameObject.SetActive(true);
			this.LabelTokenQty.transform.parent.gameObject.SetActive(false);
		}
		else
		{
			this.lblGold.transform.parent.gameObject.SetActive(false);
			this.LabelTokenQty.transform.parent.gameObject.SetActive(true);
			this.LabelTokenQty.parent.GetComponent<UIItemTooltip>().SetItem(Items.Get(UIMiniShop.TokenID));
			this.UpdateTokenQty();
		}
		Session.MyPlayerData.ItemAdded += this.OnItemUpdated;
		Session.MyPlayerData.ItemRemoved += this.OnItemUpdated;
		Session.MyPlayerData.ItemUpdated += this.OnItemUpdated;
	}

	// Token: 0x06002FD6 RID: 12246 RVA: 0x00147ABE File Offset: 0x00145CBE
	private void OnItemUpdated(InventoryItem obj)
	{
		this.UpdateTokenQty();
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x00147AC8 File Offset: 0x00145CC8
	private void UpdateTokenQty()
	{
		this.LabelTokenQty.text = (from x in Session.MyPlayerData.items
		where x.ID == UIMiniShop.TokenID
		select x).Sum((InventoryItem x) => x.Qty).ToString();
	}

	// Token: 0x06002FD8 RID: 12248 RVA: 0x00147B3C File Offset: 0x00145D3C
	public void refresh()
	{
		foreach (UIShopItem uishopItem in this.itemGOs)
		{
			uishopItem.gameObject.transform.SetAsLastSibling();
			this.itemGOpool.Release(uishopItem.gameObject);
			uishopItem.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		foreach (Item item in this.shopitems)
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
	}

	// Token: 0x06002FD9 RID: 12249 RVA: 0x00147C74 File Offset: 0x00145E74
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

	// Token: 0x06002FDA RID: 12250 RVA: 0x00147D0F File Offset: 0x00145F0F
	private void ShowDetail(Item item)
	{
		this.uiShopItemDetail.LoadBuyItem((ShopItem)item, UIMiniShop.shop, UIMiniShop.ShopType, UIMiniShop.TokenID);
	}

	// Token: 0x06002FDB RID: 12251 RVA: 0x00147D34 File Offset: 0x00145F34
	protected override void Destroy()
	{
		UIMiniShop.ShopID = 0;
		UIMiniShop.TokenID = 0;
		Session.MyPlayerData.ItemAdded -= this.OnItemUpdated;
		Session.MyPlayerData.ItemRemoved -= this.OnItemUpdated;
		Session.MyPlayerData.ItemUpdated -= this.OnItemUpdated;
		base.Destroy();
	}

	// Token: 0x04002DF1 RID: 11761
	private UIMiniShop.ShopMode mode;

	// Token: 0x04002DF2 RID: 11762
	public static string SpriteDefault = "BlackbuttonWhiteStroked36x36";

	// Token: 0x04002DF3 RID: 11763
	public static string SpriteSelected = "WhiteButton27x27";

	// Token: 0x04002DF4 RID: 11764
	private static UIMiniShop instance;

	// Token: 0x04002DF5 RID: 11765
	private static int ShopID;

	// Token: 0x04002DF6 RID: 11766
	private static Shop shop;

	// Token: 0x04002DF7 RID: 11767
	private static ShopType ShopType;

	// Token: 0x04002DF8 RID: 11768
	private static int TokenID;

	// Token: 0x04002DF9 RID: 11769
	public IEnumerable<Item> shopitems;

	// Token: 0x04002DFA RID: 11770
	public GameObject itemGOprefab;

	// Token: 0x04002DFB RID: 11771
	private Transform container;

	// Token: 0x04002DFC RID: 11772
	private List<UIShopItem> itemGOs;

	// Token: 0x04002DFD RID: 11773
	private UIShopItem selectedItem;

	// Token: 0x04002DFE RID: 11774
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002DFF RID: 11775
	public UIShopItemDetail uiShopItemDetail;

	// Token: 0x04002E00 RID: 11776
	public UILabel lblTitle;

	// Token: 0x04002E01 RID: 11777
	public UILabel LabelTokenQty;

	// Token: 0x02000D79 RID: 3449
	private enum ShopMode
	{
		// Token: 0x040050DB RID: 20699
		Buy,
		// Token: 0x040050DC RID: 20700
		Sell
	}
}
