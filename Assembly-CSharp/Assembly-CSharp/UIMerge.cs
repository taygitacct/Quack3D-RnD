using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006A5 RID: 1701
public class UIMerge : UIMenuWindow
{
	// Token: 0x06002FA8 RID: 12200 RVA: 0x0014605C File Offset: 0x0014425C
	public static void Load(int msid)
	{
		if (UIMerge.currentShopID != msid)
		{
			UIMerge.currentShopID = msid;
			if (MergeShops.Get(msid) == null)
			{
				Game.Instance.MergeShopLoaded += UIMerge.MergeShopDataLoaded;
				Game.Instance.SendMergeShopsRequest(msid);
				return;
			}
			UIMerge.loadedMergeShops(MergeShops.Get(msid));
		}
	}

	// Token: 0x06002FA9 RID: 12201 RVA: 0x001460AC File Offset: 0x001442AC
	public static void MergeShopDataLoaded(MergeShop mergeshop, string message)
	{
		Game.Instance.MergeShopLoaded -= UIMerge.MergeShopDataLoaded;
		if (mergeshop != null)
		{
			UIMerge.loadedMergeShops(mergeshop);
			return;
		}
		UIMerge.currentShopID = 0;
		MessageBox.Show("Restricted Access", message, null);
	}

	// Token: 0x06002FAA RID: 12202 RVA: 0x001460E0 File Offset: 0x001442E0
	public static void loadedMergeShops(MergeShop mergeshop)
	{
		UIMerge.currentShop = MergeShops.Get(UIMerge.currentShopID);
		if (UIMerge.instance == null)
		{
			UIMerge.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/MergeUI"), UIManager.Instance.transform).GetComponent<UIMerge>();
			UIMerge.instance.Init();
		}
		UIMerge.instance.mode = UIMerge.ShopMode.Shop;
		UIMerge.instance.lblTitle.text = UIMerge.currentShop.Name;
		UIMerge.instance.curmerges = (from p in UIMerge.currentShop.Merges.Values
		where p.IsVisibleInStore()
		orderby p.SortOrder
		select p).ToList<Merge>();
		UIMerge.instance.refresh();
	}

	// Token: 0x06002FAB RID: 12203 RVA: 0x001461CC File Offset: 0x001443CC
	public static void LoadMergeInventory()
	{
		if (UIMerge.instance == null)
		{
			UIMerge.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/MergeUI"), UIManager.Instance.transform).GetComponent<UIMerge>();
			UIMerge.instance.Init();
		}
		UIMerge.instance.mode = UIMerge.ShopMode.Inventory;
		UIMerge.instance.lblTitle.text = "Crafting";
		UIMerge.instance.curmerges = Session.MyPlayerData.merges;
		UIMerge.instance.refresh();
	}

	// Token: 0x06002FAC RID: 12204 RVA: 0x00146250 File Offset: 0x00144450
	protected override void Init()
	{
		base.Init();
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIInventoryMerge>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		Session.MyPlayerData.MergeAdded += this.MergeAdded;
		Session.MyPlayerData.MergeRemoved += this.MergeRemoved;
		this.mergeDetail.Visible = false;
	}

	// Token: 0x06002FAD RID: 12205 RVA: 0x001462DA File Offset: 0x001444DA
	public static void Toggle()
	{
		if (UIMerge.instance == null)
		{
			UIMerge.LoadMergeInventory();
			return;
		}
		UIMerge.instance.Close();
	}

	// Token: 0x06002FAE RID: 12206 RVA: 0x001462FC File Offset: 0x001444FC
	public void MergeAdded(Merge merge)
	{
		if (this.mode == UIMerge.ShopMode.Inventory)
		{
			this.curmerges = Session.MyPlayerData.merges;
			this.refresh();
		}
		if (this.mergeDetail.merge.MergeID == merge.MergeID)
		{
			this.mergeDetail.LoadMerge(merge, UIMerge.currentShopID);
		}
	}

	// Token: 0x06002FAF RID: 12207 RVA: 0x00146354 File Offset: 0x00144554
	private void MergeRemoved(Merge merge)
	{
		MessageBox.Show("Crafted Item", merge.Name + " crafted successfully!", null);
		if (this.mode == UIMerge.ShopMode.Inventory)
		{
			this.curmerges = Session.MyPlayerData.merges;
			this.refresh();
		}
		if (this.mergeDetail.merge.MergeID == merge.MergeID)
		{
			if (this.mode == UIMerge.ShopMode.Inventory)
			{
				if (this.curmerges.Count == 0)
				{
					this.Close();
					return;
				}
				this.mergeDetail.LoadMerge(this.curmerges[0], UIMerge.currentShopID);
				return;
			}
			else
			{
				Merge m = (from x in this.curmerges
				where x.MergeID == merge.MergeID
				select x).FirstOrDefault<Merge>();
				this.mergeDetail.LoadMerge(m, UIMerge.currentShopID);
			}
		}
	}

	// Token: 0x06002FB0 RID: 12208 RVA: 0x00146434 File Offset: 0x00144634
	public void refresh()
	{
		foreach (UIInventoryMerge uiinventoryMerge in this.itemGOs)
		{
			this.itemGOpool.Release(uiinventoryMerge.gameObject);
			uiinventoryMerge.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		foreach (Merge merge in this.curmerges)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIInventoryMerge component = gameObject.GetComponent<UIInventoryMerge>();
			component.Init(merge);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
		}
		this.refreshDetail();
	}

	// Token: 0x06002FB1 RID: 12209 RVA: 0x00146544 File Offset: 0x00144744
	private void OnItemClicked(UIItem si)
	{
		if (this.selectedItem != null)
		{
			this.selectedItem.Selected = false;
		}
		this.selectedItem = (si as UIInventoryMerge);
		this.selectedItem.Selected = true;
		this.refreshDetail();
	}

	// Token: 0x06002FB2 RID: 12210 RVA: 0x00146580 File Offset: 0x00144780
	private void refreshDetail()
	{
		if (this.mergeDetail != null && this.selectedItem != null)
		{
			Merge merge = (from x in Session.MyPlayerData.merges
			where x.MergeID == this.selectedItem.merge.MergeID
			select x).FirstOrDefault<Merge>();
			if (merge == null)
			{
				this.mergeDetail.LoadMerge(this.selectedItem.merge, UIMerge.currentShopID);
				return;
			}
			this.mergeDetail.LoadMerge(merge, UIMerge.currentShopID);
		}
	}

	// Token: 0x06002FB3 RID: 12211 RVA: 0x001465FC File Offset: 0x001447FC
	protected override void Destroy()
	{
		if (UIMerge.instance)
		{
			UIMerge.instance = null;
		}
		UIMerge.currentShopID = 0;
		this.recordCompletes();
		Session.MyPlayerData.MergeAdded -= this.MergeAdded;
		Session.MyPlayerData.MergeRemoved -= this.MergeRemoved;
		base.Destroy();
	}

	// Token: 0x06002FB4 RID: 12212 RVA: 0x0014665C File Offset: 0x0014485C
	private void recordCompletes()
	{
		int num = 0;
		for (int i = 0; i < Session.MyPlayerData.merges.Count; i++)
		{
			if (Session.MyPlayerData.merges[i].MergeMinutes <= 0f || (Session.MyPlayerData.merges[i].TSComplete.Value - GameTime.ServerTime).TotalSeconds <= 0.0)
			{
				num++;
			}
		}
		PlayerPrefs.SetInt("recordedMergeTotal", num);
	}

	// Token: 0x04002DBD RID: 11709
	private UIMerge.ShopMode mode;

	// Token: 0x04002DBE RID: 11710
	public static Color colorbtndefault = new Color(0.78431374f, 0.78431374f, 0.78431374f);

	// Token: 0x04002DBF RID: 11711
	public static Color colorbtnselected = new Color(0.8666667f, 0.50980395f, 0.08627451f);

	// Token: 0x04002DC0 RID: 11712
	private static UIMerge instance;

	// Token: 0x04002DC1 RID: 11713
	public static int currentShopID;

	// Token: 0x04002DC2 RID: 11714
	public static MergeShop currentShop;

	// Token: 0x04002DC3 RID: 11715
	public List<Merge> curmerges;

	// Token: 0x04002DC4 RID: 11716
	public GameObject itemGOprefab;

	// Token: 0x04002DC5 RID: 11717
	private Transform container;

	// Token: 0x04002DC6 RID: 11718
	private List<UIInventoryMerge> itemGOs;

	// Token: 0x04002DC7 RID: 11719
	private UIInventoryMerge selectedItem;

	// Token: 0x04002DC8 RID: 11720
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002DC9 RID: 11721
	public UIMergeDetail mergeDetail;

	// Token: 0x04002DCA RID: 11722
	public UILabel lblTitle;

	// Token: 0x02000D73 RID: 3443
	private enum ShopMode
	{
		// Token: 0x040050CD RID: 20685
		Shop,
		// Token: 0x040050CE RID: 20686
		Inventory
	}
}
