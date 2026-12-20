using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000697 RID: 1687
public class UILoot : UIWindow
{
	// Token: 0x170004CD RID: 1229
	// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x0012CB4A File Offset: 0x0012AD4A
	public static UILoot Instance
	{
		get
		{
			return UILoot.instance;
		}
	}

	// Token: 0x06002EB2 RID: 11954 RVA: 0x0012CB54 File Offset: 0x0012AD54
	public static void Load(ComLoot loot)
	{
		if (UILoot.instance == null)
		{
			UIWindow.ClearWindows();
			UILoot.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Loot"), UIManager.Instance.transform).GetComponent<UILoot>();
			UILoot.instance.Init();
		}
		UILoot.SelectedLootBag = loot;
		UILoot.instance.showingAllLoot = false;
		UILoot.instance.InitLoot(new List<ComLoot>
		{
			loot
		});
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x0012CBC7 File Offset: 0x0012ADC7
	public static void Toggle()
	{
		if (UILoot.instance == null)
		{
			UILoot.LoadAllNear();
			return;
		}
		UILoot.instance.Close();
	}

	// Token: 0x06002EB4 RID: 11956 RVA: 0x0012CBE8 File Offset: 0x0012ADE8
	public static void LoadAllNear()
	{
		if (LootBags.Bags.Count == 0)
		{
			return;
		}
		if (UILoot.instance == null)
		{
			UIWindow.ClearWindows();
			UILoot.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Loot"), UIManager.Instance.transform).GetComponent<UILoot>();
			UILoot.instance.Init();
		}
		UILoot.instance.showingAllLoot = true;
		UILoot.instance.InitLoot(LootBags.Bags.Values.ToList<ComLoot>());
	}

	// Token: 0x06002EB5 RID: 11957 RVA: 0x0012CC68 File Offset: 0x0012AE68
	protected override void Init()
	{
		base.Init();
		this.container = this.itemGOprefab.transform.parent;
		this.uiLootItems = new List<UILootItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		AudioManager.PlaySfx("sfx_engine_equip");
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnLootAll.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnLootAllClick));
		this.labelLootAll.text = "Loot All";
		if (Platform.IsDesktop && SettingsManager.GetKeyCodeByAction(InputAction.LootAll) != KeyCode.None)
		{
			UILabel uilabel = this.labelLootAll;
			uilabel.text = uilabel.text + " [" + SettingsManager.GetHotkeyByAction(InputAction.LootAll) + "]";
		}
	}

	// Token: 0x06002EB6 RID: 11958 RVA: 0x0012CD6D File Offset: 0x0012AF6D
	private void OnEnable()
	{
		LootBags.LootItemRemoved += this.OnLootItemRemoved;
		LootBags.BagAdded += this.OnLootAdded;
		LootBags.BagRemoved += this.OnLootRemoved;
	}

	// Token: 0x06002EB7 RID: 11959 RVA: 0x0012CDA2 File Offset: 0x0012AFA2
	private void OnDisable()
	{
		LootBags.LootItemRemoved -= this.OnLootItemRemoved;
		LootBags.BagAdded -= this.OnLootAdded;
		LootBags.BagRemoved -= this.OnLootRemoved;
	}

	// Token: 0x06002EB8 RID: 11960 RVA: 0x0012CDD8 File Offset: 0x0012AFD8
	public void OnCloseClick(GameObject go)
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnLootAll.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnLootAllClick));
		this.Close();
	}

	// Token: 0x06002EB9 RID: 11961 RVA: 0x0012CE4D File Offset: 0x0012B04D
	private void InitLoot(List<ComLoot> lootList)
	{
		this.allLoot.Clear();
		this.AddLoot(lootList);
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x06002EBA RID: 11962 RVA: 0x0012CE78 File Offset: 0x0012B078
	private void AddLoot(List<ComLoot> lootList)
	{
		foreach (ComLoot item in lootList)
		{
			this.allLoot.Add(item);
		}
		this.Refresh();
	}

	// Token: 0x06002EBB RID: 11963 RVA: 0x0012CED4 File Offset: 0x0012B0D4
	private void OnLootItemRemoved(int LootBagID, int LootItemID)
	{
		for (int i = this.uiLootItems.Count - 1; i >= 0; i--)
		{
			UILootItem uilootItem = this.uiLootItems[i];
			LootItem lootItem = uilootItem.Item as LootItem;
			if (lootItem != null && lootItem.LootBagID == LootBagID && lootItem.LootItemID == LootItemID)
			{
				uilootItem.gameObject.transform.SetAsLastSibling();
				this.itemGOpool.Release(uilootItem.gameObject);
				uilootItem.Clicked -= this.OnItemClicked;
				this.uiLootItems.RemoveAt(i);
				break;
			}
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().InvalidateBounds();
		this.container.parent.GetComponent<UIPanel>().SetDirty();
	}

	// Token: 0x06002EBC RID: 11964 RVA: 0x0012CFA4 File Offset: 0x0012B1A4
	private void OnLootAdded(int lootID)
	{
		if (!this.showingAllLoot)
		{
			return;
		}
		ComLoot item;
		if (LootBags.Bags.TryGetValue(lootID, out item))
		{
			this.AddLoot(new List<ComLoot>
			{
				item
			});
		}
	}

	// Token: 0x06002EBD RID: 11965 RVA: 0x0012CFDC File Offset: 0x0012B1DC
	private void OnLootRemoved(int lootID)
	{
		this.allLoot.RemoveAll((ComLoot p) => p.ID == lootID);
		if (this.allLoot.Count == 0)
		{
			this.Close();
			return;
		}
		this.Refresh();
	}

	// Token: 0x06002EBE RID: 11966 RVA: 0x0012D028 File Offset: 0x0012B228
	private void Refresh()
	{
		foreach (UILootItem uilootItem in this.uiLootItems)
		{
			if (uilootItem != null)
			{
				this.itemGOpool.Release(uilootItem.gameObject);
				uilootItem.Clicked -= this.OnItemClicked;
			}
		}
		this.uiLootItems.Clear();
		this.allLoot = (from loot in this.allLoot
		orderby loot.timeStamp
		select loot).ToList<ComLoot>();
		foreach (ComLoot comLoot in this.allLoot)
		{
			foreach (LootItem item in comLoot.Items)
			{
				this.MakeItem(item, comLoot);
			}
		}
		this.container.GetComponent<UIGrid>().Reposition();
	}

	// Token: 0x06002EBF RID: 11967 RVA: 0x0012D174 File Offset: 0x0012B374
	private void MakeItem(LootItem item, ComLoot lootBag)
	{
		GameObject gameObject = this.itemGOpool.Get();
		gameObject.transform.SetParent(this.container, false);
		gameObject.SetActive(true);
		UILootItem component = gameObject.GetComponent<UILootItem>();
		component.modifierRarity = item.RarityModifier;
		component.Init(item);
		component.InitLoot(lootBag);
		component.Clicked += this.OnItemClicked;
		LootItem lootItem = component.Item as LootItem;
		if (lootItem != null)
		{
			lootItem.LootBagID = lootBag.ID;
		}
		this.uiLootItems.Add(component);
	}

	// Token: 0x06002EC0 RID: 11968 RVA: 0x0012D200 File Offset: 0x0012B400
	private void OnItemClicked(UIItem uiItem)
	{
		LootItem lootItem = uiItem.Item as LootItem;
		if (lootItem == null)
		{
			Debug.LogWarning("item needs to be a LootItem");
			return;
		}
		string notificationText;
		if (!this.CanHaveItem(lootItem, out notificationText))
		{
			Notification.ShowText(notificationText, 3f);
			return;
		}
		Game.Instance.SendLootItemRequest(lootItem.LootBagID, lootItem.LootItemID);
	}

	// Token: 0x06002EC1 RID: 11969 RVA: 0x0012D254 File Offset: 0x0012B454
	private bool CanHaveItem(Item item, out string msg)
	{
		msg = "";
		Func<InventoryItem, bool> <>9__1;
		if (item == null)
		{
			msg = "Invalid Item";
		}
		else if (!Session.MyPlayerData.HasRoomInInventory(item))
		{
			msg = "Inventory is full";
		}
		else if (item.IsUnique && Session.MyPlayerData.allItems.Values.Any(delegate(List<InventoryItem> x)
		{
			Func<InventoryItem, bool> predicate;
			if ((predicate = <>9__1) == null)
			{
				predicate = (<>9__1 = ((InventoryItem y) => y.ID == item.ID && y.BankID > 0));
			}
			return x.Any(predicate);
		}))
		{
			msg = "This item is in your bank. Cannot have multiple of this item";
		}
		else if (item.IsUnique && Session.MyPlayerData.HasMaxOfUniqueItem(item))
		{
			if (item.MaxStack == 1)
			{
				msg = "Cannot have multiple of this item";
			}
			else
			{
				msg = "Cannot have multiple stacks of this item";
			}
		}
		return string.IsNullOrEmpty(msg);
	}

	// Token: 0x06002EC2 RID: 11970 RVA: 0x0012D320 File Offset: 0x0012B520
	public void OnLootAllClick(GameObject go)
	{
		List<Item> source = new List<Item>();
		if (UILoot.Instance.showingAllLoot)
		{
			source = (from ui in this.uiLootItems
			select ui.Item).ToList<Item>();
		}
		else
		{
			source = (from ui in UILoot.SelectedLootBag.Items
			select ui).ToList<Item>();
		}
		List<Item> list = (from p in source
		where p.MaxStack <= 1
		select p).ToList<Item>();
		list.AddRange(from p in source
		where p.MaxStack > 1
		select p into i
		group i by i.ID into p
		select new Item(p.First<Item>(), p.Sum((Item s) => s.Qty)));
		foreach (Item item in list)
		{
			string notificationText = "";
			if (!this.CanHaveItem(item, out notificationText))
			{
				Notification.ShowText(notificationText, 3f);
				break;
			}
		}
		List<Item> list2 = list.Where(delegate(Item p)
		{
			string text;
			return this.CanHaveItem(p, out text);
		}).ToList<Item>();
		if (list2.Count > 0)
		{
			if (!Session.MyPlayerData.HasRoomInInventory(list2))
			{
				Notification.ShowText("Not enough room in inventory to loot all", 3f);
			}
			if (UILoot.instance.showingAllLoot)
			{
				Game.Instance.SendLootAllItemsRequest();
				return;
			}
			Game.Instance.SendLootBagRequest(UILoot.SelectedLootBag.ID);
		}
	}

	// Token: 0x06002EC3 RID: 11971 RVA: 0x0012D508 File Offset: 0x0012B708
	protected override void Destroy()
	{
		foreach (UILootItem uilootItem in this.uiLootItems)
		{
			uilootItem.Clicked -= this.OnItemClicked;
		}
		base.Destroy();
	}

	// Token: 0x04002CC3 RID: 11459
	public UIButton btnClose;

	// Token: 0x04002CC4 RID: 11460
	public GameObject itemGOprefab;

	// Token: 0x04002CC5 RID: 11461
	public UIButton btnLootAll;

	// Token: 0x04002CC6 RID: 11462
	public UILabel labelLootAll;

	// Token: 0x04002CC7 RID: 11463
	public static ComLoot SelectedLootBag;

	// Token: 0x04002CC8 RID: 11464
	private static UILoot instance;

	// Token: 0x04002CC9 RID: 11465
	private List<ComLoot> allLoot = new List<ComLoot>();

	// Token: 0x04002CCA RID: 11466
	private Transform container;

	// Token: 0x04002CCB RID: 11467
	private List<UILootItem> uiLootItems;

	// Token: 0x04002CCC RID: 11468
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002CCD RID: 11469
	private bool showingAllLoot;
}
