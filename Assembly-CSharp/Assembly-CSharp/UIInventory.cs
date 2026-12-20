using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using StatCurves;
using UnityEngine;

// Token: 0x02000682 RID: 1666
public class UIInventory : UIMenuWindow
{
	// Token: 0x170004B9 RID: 1209
	// (get) Token: 0x06002D68 RID: 11624 RVA: 0x001203A3 File Offset: 0x0011E5A3
	// (set) Token: 0x06002D69 RID: 11625 RVA: 0x001203B8 File Offset: 0x0011E5B8
	public static UIInventory.InventoryScope CurrentScope
	{
		get
		{
			if (Session.MyPlayerData == null)
			{
				return UIInventory.InventoryScope.All;
			}
			return Session.MyPlayerData.InventoryScope;
		}
		private set
		{
			if (Session.MyPlayerData != null)
			{
				Session.MyPlayerData.InventoryScope = value;
			}
		}
	}

	// Token: 0x170004BA RID: 1210
	// (get) Token: 0x06002D6A RID: 11626 RVA: 0x001203CC File Offset: 0x0011E5CC
	private bool ScopeApplies
	{
		get
		{
			return !(this is UIBankInventory);
		}
	}

	// Token: 0x06002D6B RID: 11627 RVA: 0x001203DA File Offset: 0x0011E5DA
	public static bool PassesScope(InventoryItem item, UIInventory.InventoryScope scope)
	{
		switch (scope)
		{
		case UIInventory.InventoryScope.Bag:
			return item.TakesBagSpace;
		case UIInventory.InventoryScope.Mine:
			return item.IsMine;
		case UIInventory.InventoryScope.AccountItems:
			return item.IsAccountWide;
		default:
			return true;
		}
	}

	// Token: 0x06002D6C RID: 11628 RVA: 0x00120408 File Offset: 0x0011E608
	public static List<InventoryItem> ApplyScope(IEnumerable<InventoryItem> items)
	{
		UIInventory.InventoryScope scope = UIInventory.CurrentScope;
		List<InventoryItem> list = items.ToList<InventoryItem>();
		UIInventory.CountOtherCopies(list, scope);
		if (scope != UIInventory.InventoryScope.All)
		{
			return (from x in list
			where UIInventory.PassesScope(x, scope)
			select x).ToList<InventoryItem>();
		}
		List<InventoryItem> list2 = new List<InventoryItem>();
		Dictionary<int, List<InventoryItem>> dictionary = new Dictionary<int, List<InventoryItem>>();
		foreach (InventoryItem inventoryItem in list)
		{
			if (!inventoryItem.IsAccountWide)
			{
				list2.Add(inventoryItem);
			}
			else
			{
				List<InventoryItem> list3;
				if (!dictionary.TryGetValue(inventoryItem.ID, out list3))
				{
					list3 = new List<InventoryItem>();
					dictionary[inventoryItem.ID] = list3;
				}
				list3.Add(inventoryItem);
			}
		}
		foreach (List<InventoryItem> list4 in dictionary.Values)
		{
			if (list4.Count == 1)
			{
				list2.Add(list4[0]);
			}
			else
			{
				List<InventoryItem> list5 = (from x in list4
				where x.IsMine || x.IsEquipped
				select x).ToList<InventoryItem>();
				if (list5.Count == 0)
				{
					list5.Add(UIInventory.BestCopy(list4));
				}
				list2.AddRange(list5);
			}
		}
		return list2;
	}

	// Token: 0x06002D6D RID: 11629 RVA: 0x00120588 File Offset: 0x0011E788
	private static void CountOtherCopies(List<InventoryItem> pool, UIInventory.InventoryScope scope)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (InventoryItem inventoryItem in pool)
		{
			if (inventoryItem.IsAccountWide)
			{
				int num;
				dictionary.TryGetValue(inventoryItem.ID, out num);
				dictionary[inventoryItem.ID] = num + 1;
			}
		}
		foreach (InventoryItem inventoryItem2 in pool)
		{
			inventoryItem2.OtherCopiesNotShown = ((inventoryItem2.IsAccountWide && scope != UIInventory.InventoryScope.AccountItems) ? (dictionary[inventoryItem2.ID] - 1) : 0);
		}
	}

	// Token: 0x06002D6E RID: 11630 RVA: 0x00120658 File Offset: 0x0011E858
	private static InventoryItem BestCopy(List<InventoryItem> copies)
	{
		return (from x in copies
		orderby x.InvLevel descending
		select x).ThenByDescending(delegate(InventoryItem x)
		{
			if (x.modifier == null)
			{
				return 0;
			}
			return (int)x.modifier.rarity;
		}).ThenByDescending((InventoryItem x) => x.GetCombatPower()).ThenBy((InventoryItem x) => x.CharItemID).First<InventoryItem>();
	}

	// Token: 0x06002D6F RID: 11631 RVA: 0x001206FC File Offset: 0x0011E8FC
	private int[] CountItemsPerScope()
	{
		int[] array = new int[4];
		if (Session.MyPlayerData == null || !Session.MyPlayerData.allItems.ContainsKey(0))
		{
			return array;
		}
		foreach (InventoryItem inventoryItem in Session.MyPlayerData.allItems[0])
		{
			if (!inventoryItem.IsHidden && inventoryItem.Type != ItemType.HouseItem && inventoryItem.Type != ItemType.Map)
			{
				for (int i = 0; i < 4; i++)
				{
					if (UIInventory.PassesScope(inventoryItem, (UIInventory.InventoryScope)i))
					{
						array[i]++;
					}
				}
			}
		}
		return array;
	}

	// Token: 0x06002D70 RID: 11632 RVA: 0x001207B4 File Offset: 0x0011E9B4
	private string ScopePrefix()
	{
		if (!this.ScopeApplies || UIInventory.CurrentScope == UIInventory.InventoryScope.All)
		{
			return "";
		}
		if (this.inventoryTabs.CurrentCategory == UIInventory.FilterType.All && UIInventory.CurrentScope != UIInventory.InventoryScope.Mine)
		{
			return "";
		}
		return UIInventory.ScopeLabels[UIInventory.CurrentScope] + " - ";
	}

	// Token: 0x06002D71 RID: 11633 RVA: 0x0012080A File Offset: 0x0011EA0A
	public void SetScope(UIInventory.InventoryScope scope)
	{
		if (scope == UIInventory.CurrentScope)
		{
			return;
		}
		UIInventory.CurrentScope = scope;
		this.Refresh(true);
	}

	// Token: 0x170004BB RID: 1211
	// (get) Token: 0x06002D72 RID: 11634 RVA: 0x00120822 File Offset: 0x0011EA22
	// (set) Token: 0x06002D73 RID: 11635 RVA: 0x00120829 File Offset: 0x0011EA29
	public static UIInventory Instance { get; private set; }

	// Token: 0x170004BC RID: 1212
	// (get) Token: 0x06002D74 RID: 11636 RVA: 0x00120831 File Offset: 0x0011EA31
	// (set) Token: 0x06002D75 RID: 11637 RVA: 0x00120839 File Offset: 0x0011EA39
	public int CurrentBank { get; protected set; }

	// Token: 0x06002D76 RID: 11638 RVA: 0x00120842 File Offset: 0x0011EA42
	public static void Load()
	{
		if (UIInventory.Instance == null)
		{
			UIInventory.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Inventory2"), UIManager.Instance.transform).GetComponent<UIInventory>();
			UIInventory.Instance.Init();
		}
	}

	// Token: 0x06002D77 RID: 11639 RVA: 0x00120880 File Offset: 0x0011EA80
	private void RefreshItemCategories()
	{
		HashSet<UIInventory.FilterType> hashSet = new HashSet<UIInventory.FilterType>();
		this.itemCategories.Clear();
		this.categoryCounts.Clear();
		int num = Enum.GetNames(typeof(UIInventory.FilterType)).Length;
		for (int i = 0; i < num; i++)
		{
			this.categoryCounts.Add(0);
		}
		foreach (InventoryItem inventoryItem in this.currentItems)
		{
			List<UIInventory.FilterType> categoriesForItem = UIInventory.GetCategoriesForItem(inventoryItem);
			if (inventoryItem.IsNew)
			{
				hashSet.UnionWith(categoriesForItem);
			}
			foreach (UIInventory.FilterType filterType in categoriesForItem)
			{
				List<int> list = this.categoryCounts;
				int index = (int)filterType;
				int value = list[index] + 1;
				list[index] = value;
			}
			HashSet<UIInventory.FilterType> hashSet2;
			if (this.itemCategories.TryGetValue(inventoryItem.CharItemID, out hashSet2))
			{
				hashSet2.UnionWith(categoriesForItem);
			}
			else
			{
				this.itemCategories[inventoryItem.CharItemID] = new HashSet<UIInventory.FilterType>();
				this.itemCategories[inventoryItem.CharItemID].UnionWith(categoriesForItem);
			}
		}
		if (this.inventoryTabs != null && !(this is UIBankInventory))
		{
			this.inventoryTabs.RefreshCategoryCounts(this.categoryCounts, hashSet);
			this.inventoryTabs.RefreshScopeState(UIInventory.CurrentScope, this.CountItemsPerScope());
		}
		Action<List<int>> action = this.onRefreshItems;
		if (action == null)
		{
			return;
		}
		action(this.categoryCounts);
	}

	// Token: 0x06002D78 RID: 11640 RVA: 0x00120A30 File Offset: 0x0011EC30
	private static bool IsArmorSlot(EquipItemSlot equip)
	{
		return equip == EquipItemSlot.Armor || equip == EquipItemSlot.Helm || equip == EquipItemSlot.Shoulders || equip == EquipItemSlot.Belt || equip == EquipItemSlot.Back || equip == EquipItemSlot.Gloves || equip == EquipItemSlot.Boots || equip == EquipItemSlot.BackAccessory || equip == EquipItemSlot.SkinDecal;
	}

	// Token: 0x06002D79 RID: 11641 RVA: 0x00120A5C File Offset: 0x0011EC5C
	public static List<UIInventory.FilterType> GetCategoriesForItem(InventoryItem item)
	{
		List<UIInventory.FilterType> list = new List<UIInventory.FilterType>();
		if (item.Type == ItemType.HouseItem)
		{
			return list;
		}
		if (item.Type == ItemType.Map)
		{
			return list;
		}
		if (item.Type != ItemType.Moment)
		{
			list.Add(UIInventory.FilterType.All);
		}
		if (item.TakesBagSpace)
		{
			list.Add(UIInventory.FilterType.Bag);
		}
		if (item.IsEquipped)
		{
			list.Add(UIInventory.FilterType.Equipped);
		}
		if (item.Type == ItemType.Crystal)
		{
			list.Add(UIInventory.FilterType.Crystal);
			list.Add(UIInventory.FilterType.AllItems);
		}
		if (item.Type == ItemType.Fish)
		{
			list.Add(UIInventory.FilterType.Fish);
		}
		if (item.Type == ItemType.Bobber)
		{
			list.Add(UIInventory.FilterType.Bobber);
		}
		if (ItemSlots.IsWeaponSlot(item.EquipSlot) || ItemSlots.IsToolSlot(item.EquipSlot))
		{
			list.Add(UIInventory.FilterType.AllWeapons);
		}
		if (UIInventory.IsArmorSlot(item.EquipSlot))
		{
			list.Add(UIInventory.FilterType.AllArmor);
		}
		if (item.EquipSlot == EquipItemSlot.Weapon)
		{
			list.Add(UIInventory.FilterType.Melee);
		}
		if (item.EquipSlot == EquipItemSlot.SkinDecal)
		{
			list.Add(UIInventory.FilterType.SkinDecals);
		}
		if (item.EquipSlot == EquipItemSlot.Bow)
		{
			list.Add(UIInventory.FilterType.Bow);
		}
		if (item.EquipSlot == EquipItemSlot.Pistol)
		{
			list.Add(UIInventory.FilterType.Pistol);
		}
		if (item.EquipSlot == EquipItemSlot.FishingRod)
		{
			list.Add(UIInventory.FilterType.FishingRod);
		}
		if (item.EquipSlot == EquipItemSlot.Armor)
		{
			list.Add(UIInventory.FilterType.Armor);
		}
		if (item.EquipSlot == EquipItemSlot.Helm)
		{
			list.Add(UIInventory.FilterType.Helm);
		}
		if (item.EquipSlot == EquipItemSlot.BackAccessory)
		{
			list.Add(UIInventory.FilterType.BackAccessory);
		}
		if (item.EquipSlot == EquipItemSlot.Shoulders)
		{
			list.Add(UIInventory.FilterType.Shoulders);
		}
		if (item.EquipSlot == EquipItemSlot.Belt)
		{
			list.Add(UIInventory.FilterType.Belt);
		}
		if (item.EquipSlot == EquipItemSlot.Back)
		{
			list.Add(UIInventory.FilterType.Cape);
		}
		if (item.EquipSlot == EquipItemSlot.Gloves)
		{
			list.Add(UIInventory.FilterType.Gloves);
		}
		if (item.EquipSlot == EquipItemSlot.Boots)
		{
			list.Add(UIInventory.FilterType.Boots);
		}
		if (item.IsTravelForm)
		{
			list.Add(UIInventory.FilterType.TravelForm);
		}
		if (item.EquipSlot == EquipItemSlot.Pet)
		{
			list.Add(UIInventory.FilterType.Pet);
		}
		if (item.Type == ItemType.Token || item.Type == ItemType.ClassToken || item.Type == ItemType.Moment)
		{
			list.Add(UIInventory.FilterType.Tokens);
		}
		if (item.Type == ItemType.Moment)
		{
			list.Add(UIInventory.FilterType.Moment);
		}
		if (!item.IsTravelForm && item.Type == ItemType.Consumable)
		{
			list.Add(UIInventory.FilterType.Consumable);
		}
		if (item.Type == ItemType.Fish || item.Type == ItemType.Ore || item.Type == ItemType.Bobber || item.Type == ItemType.FishingRod)
		{
			list.Add(UIInventory.FilterType.Resources);
		}
		if (!item.IsTravelForm && item.Type == ItemType.Item)
		{
			list.Add(UIInventory.FilterType.Item);
		}
		if (!item.IsTravelForm && (item.Type == ItemType.Item || item.Type == ItemType.Consumable || item.Type == ItemType.Crystal))
		{
			list.Add(UIInventory.FilterType.AllItems);
		}
		return list;
	}

	// Token: 0x06002D7A RID: 11642 RVA: 0x00120CF4 File Offset: 0x0011EEF4
	public bool IsItemInCategory(InventoryItem item, UIInventory.FilterType category)
	{
		HashSet<UIInventory.FilterType> hashSet;
		return this.itemCategories.TryGetValue(item.CharItemID, out hashSet) && hashSet.Contains(category);
	}

	// Token: 0x06002D7B RID: 11643 RVA: 0x00120D24 File Offset: 0x0011EF24
	private bool IsInSearch(InventoryItem item)
	{
		if (this.search == null)
		{
			return true;
		}
		this.search = this.search.Trim();
		return this.search == string.Empty || item.Name.ToLower().Contains(this.search);
	}

	// Token: 0x06002D7C RID: 11644 RVA: 0x00120D76 File Offset: 0x0011EF76
	public static void Toggle()
	{
		if (UIInventory.Instance == null)
		{
			UIInventory.Load();
			return;
		}
		UIInventory.Instance.Close();
	}

	// Token: 0x06002D7D RID: 11645 RVA: 0x00120D95 File Offset: 0x0011EF95
	public void UpdateSearch()
	{
		this.search = this.SearchInput.value.ToLower();
		this.Refresh(true);
	}

	// Token: 0x06002D7E RID: 11646 RVA: 0x00120DB4 File Offset: 0x0011EFB4
	public void ClearSearch()
	{
		this.search = "";
		this.SearchInput.value = "";
		this.Refresh(true);
	}

	// Token: 0x06002D7F RID: 11647 RVA: 0x00120DD8 File Offset: 0x0011EFD8
	protected override void Init()
	{
		base.Init();
		this.Setup();
	}

	// Token: 0x06002D80 RID: 11648 RVA: 0x00120DE8 File Offset: 0x0011EFE8
	protected virtual void Setup()
	{
		this.currentItems = (from x in Session.MyPlayerData.allItems[this.CurrentBank]
		where !x.IsHidden && x.Type != ItemType.HouseItem && x.Type != ItemType.Map
		select x).ToList<InventoryItem>();
		if (this.lblGold != null)
		{
			this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		}
		if (this.lblMC != null)
		{
			this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		}
		this.InventorySizeLabel.text = string.Format("({0} / {1})", this.currentItems.Count((InventoryItem p) => p.TakesBagSpace), Session.MyPlayerData.BagSlots);
		if (this.uiInventoryItemDetail != null)
		{
			this.uiInventoryItemDetail.Visible = false;
		}
		this.inventoryTabs.Init(this.currentItems, null);
		UIInventoryTabs uiinventoryTabs = this.inventoryTabs;
		uiinventoryTabs.onFilterButtonClicked = (Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>)Delegate.Combine(uiinventoryTabs.onFilterButtonClicked, new Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>(this.OnFilterButtonClicked));
		UIInventoryTabs uiinventoryTabs2 = this.inventoryTabs;
		uiinventoryTabs2.onSortButtonClicked = (Action<UIInventory.SortType>)Delegate.Combine(uiinventoryTabs2.onSortButtonClicked, new Action<UIInventory.SortType>(this.OnSortButtonClicked));
		UIInventoryTabs uiinventoryTabs3 = this.inventoryTabs;
		uiinventoryTabs3.onScopeClicked = (Action<UIInventory.InventoryScope>)Delegate.Combine(uiinventoryTabs3.onScopeClicked, new Action<UIInventory.InventoryScope>(this.SetScope));
		this.itemPool.Init(this.PooledScrollview, delegate(UIInventory.InventoryEntry inventoryEntry, int index, GameObject uiGO)
		{
			uiGO.SetActive(true);
			UIInventoryItem component = uiGO.GetComponent<UIInventoryItem>();
			if (inventoryEntry.InvItem != null)
			{
				component.Selected = this.selectedItems.Contains(inventoryEntry.InvItem);
				component.Init(inventoryEntry.InvItem);
				return;
			}
			component.InitAsEquipSlot(inventoryEntry.EquipCategory);
			component.Selected = false;
		}, null, 10);
		if (this.AveragePower != null)
		{
			this.AveragePower.GetComponent<UIDragScrollView>().scrollView = this.PooledScrollview.scrollView;
			this.AveragePower.transform.SetParent(this.PooledScrollview.PoolRoot, true);
			this.AveragePower.transform.localPosition = new Vector3(0f, -38f, 0f);
		}
		this.Refresh(true);
		foreach (GameObject gameObject in this.itemPool.PoolObjects)
		{
			gameObject.GetComponent<UIInventoryItem>().Clicked += this.OnItemClicked;
			gameObject.GetComponent<UIDragScrollView>().scrollView = this.PooledScrollview.scrollView;
		}
		this.setupDone = true;
		AudioManager.PlaySfx("UI_Bag_Open");
	}

	// Token: 0x06002D81 RID: 11649 RVA: 0x00121094 File Offset: 0x0011F294
	protected virtual void OnEnable()
	{
		Session.MyPlayerData.ItemAdded += this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved += this.OnItemRemoved;
		Session.MyPlayerData.ItemUpdated += this.OnItemUpdated;
		Session.MyPlayerData.ItemEquipped += this.OnItemUpdated;
		Session.MyPlayerData.ItemUnequipped += this.OnItemUpdated;
		Session.MyPlayerData.InventoryReload += this.OnInventoryReload;
		Session.MyPlayerData.BagSpaceUpdated += this.OnBagSpaceUpdated;
		if (this.BuyBagSpaceBtn)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.BuyBagSpaceBtn.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBuyBagSpaceClicked));
		}
		if (this.uiInventoryItemDetail != null)
		{
			UIInventoryItemDetail uiinventoryItemDetail = this.uiInventoryItemDetail;
			uiinventoryItemDetail.onClose = (Action)Delegate.Combine(uiinventoryItemDetail.onClose, new Action(this.OnDetailClosed));
		}
	}

	// Token: 0x06002D82 RID: 11650 RVA: 0x001211B0 File Offset: 0x0011F3B0
	protected virtual void OnDisable()
	{
		if (this.uiInventoryItemDetail != null)
		{
			UIInventoryItemDetail uiinventoryItemDetail = this.uiInventoryItemDetail;
			uiinventoryItemDetail.onClose = (Action)Delegate.Remove(uiinventoryItemDetail.onClose, new Action(this.OnDetailClosed));
		}
		if (this.BuyBagSpaceBtn)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.BuyBagSpaceBtn.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBuyBagSpaceClicked));
		}
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ItemAdded -= this.OnItemAdded;
			Session.MyPlayerData.ItemRemoved -= this.OnItemRemoved;
			Session.MyPlayerData.ItemUpdated -= this.OnItemUpdated;
			Session.MyPlayerData.ItemEquipped -= this.OnItemUpdated;
			Session.MyPlayerData.ItemUnequipped -= this.OnItemUpdated;
			Session.MyPlayerData.InventoryReload -= this.OnInventoryReload;
			Session.MyPlayerData.BagSpaceUpdated -= this.OnBagSpaceUpdated;
			foreach (InventoryItem inventoryItem in Session.MyPlayerData.items)
			{
				inventoryItem.IsNew = false;
			}
		}
	}

	// Token: 0x06002D83 RID: 11651 RVA: 0x0012131C File Offset: 0x0011F51C
	private void OnBuyBagSpaceClicked(GameObject go)
	{
		ConfirmationBuyBagSpace.Show(Session.MyPlayerData.BagSpacePurchaseInfo);
	}

	// Token: 0x06002D84 RID: 11652 RVA: 0x0012132D File Offset: 0x0011F52D
	public override void Close()
	{
		base.Close();
		AudioManager.PlaySfx("UI_Bag_Close");
	}

	// Token: 0x06002D85 RID: 11653 RVA: 0x0012133F File Offset: 0x0011F53F
	private void OnDetailClosed()
	{
		this.DeselectAll();
	}

	// Token: 0x06002D86 RID: 11654 RVA: 0x00121347 File Offset: 0x0011F547
	private void OnItemAdded(InventoryItem iItem)
	{
		this.Refresh(false);
	}

	// Token: 0x06002D87 RID: 11655 RVA: 0x00121350 File Offset: 0x0011F550
	private void OnInventoryReload()
	{
		this.Refresh(false);
	}

	// Token: 0x06002D88 RID: 11656 RVA: 0x00121359 File Offset: 0x0011F559
	private void OnBagSpaceUpdated(int purchasedBagSlots)
	{
		this.Refresh(false);
	}

	// Token: 0x06002D89 RID: 11657 RVA: 0x00121362 File Offset: 0x0011F562
	private void OnItemRemoved(InventoryItem inventoryItem)
	{
		this.Refresh(false);
	}

	// Token: 0x06002D8A RID: 11658 RVA: 0x0012136C File Offset: 0x0011F56C
	private void OnItemUpdated(InventoryItem inventoryItem)
	{
		if (this.inventoryTabs.CurrentCategory == UIInventory.FilterType.Equipped)
		{
			this.Refresh(true);
			return;
		}
		if (inventoryItem.BankID == this.CurrentBank)
		{
			foreach (GameObject gameObject in this.itemPool.PoolObjects)
			{
				UIInventoryItem component = gameObject.GetComponent<UIInventoryItem>();
				if (component.Item == inventoryItem)
				{
					component.Init(inventoryItem);
					break;
				}
			}
		}
	}

	// Token: 0x06002D8B RID: 11659 RVA: 0x001213F4 File Offset: 0x0011F5F4
	public string FindCurrentEquip()
	{
		InventoryItem inventoryItem = this.currentItems.FirstOrDefault((InventoryItem p) => p.EquipSlot == this.EquipItemSlot && p.IsStatEquip);
		if (inventoryItem != null)
		{
			return "[b]Currently[/b] " + inventoryItem.Name;
		}
		return "[b]Currently[/b] None";
	}

	// Token: 0x06002D8C RID: 11660 RVA: 0x00121434 File Offset: 0x0011F634
	public string FindCurrentCosmetic()
	{
		InventoryItem inventoryItem = this.currentItems.FirstOrDefault((InventoryItem p) => p.EquipSlot == this.EquipItemSlot && p.IsCosmeticEquip);
		if (inventoryItem != null)
		{
			return "[b]Currently[/b] " + inventoryItem.Name;
		}
		return "[b]Currently[/b] None";
	}

	// Token: 0x06002D8D RID: 11661 RVA: 0x00121472 File Offset: 0x0011F672
	public void Refresh(bool shouldReset = true)
	{
		this.RefreshCurrentItems();
		this.UpdateEquipBest(this.inventoryTabs.CurrentCategory);
		this.RefreshItemCategories();
		this.DisplayCurrentItems();
		if (shouldReset)
		{
			this.PooledScrollview.scrollView.ResetPosition();
		}
	}

	// Token: 0x06002D8E RID: 11662 RVA: 0x001214AC File Offset: 0x0011F6AC
	private void RefreshCurrentItems()
	{
		if (this.CurrentBank > 0)
		{
			this.currentItems = (from x in Session.MyPlayerData.allItems[this.CurrentBank]
			where !x.IsHidden && x.TakesBagSpace
			select x).ToList<InventoryItem>();
			return;
		}
		if (this.CurrentBank == 0)
		{
			IEnumerable<InventoryItem> enumerable = from x in Session.MyPlayerData.allItems[this.CurrentBank]
			where !x.IsHidden
			select x;
			if (!this.ScopeApplies)
			{
				this.currentItems = enumerable.ToList<InventoryItem>();
				return;
			}
			if (this.inventoryTabs.CurrentCategory == UIInventory.FilterType.Equipped)
			{
				this.currentItems = enumerable.ToList<InventoryItem>();
				UIInventory.CountOtherCopies(this.currentItems, UIInventory.CurrentScope);
				return;
			}
			this.currentItems = UIInventory.ApplyScope(enumerable);
			return;
		}
		else
		{
			this.currentItems.Clear();
			if (this.CurrentBank != -1)
			{
				return;
			}
			foreach (KeyValuePair<int, List<InventoryItem>> keyValuePair in Session.MyPlayerData.allItems)
			{
				if (keyValuePair.Key != 0)
				{
					this.currentItems.AddRange((from x in keyValuePair.Value
					where !x.IsHidden
					select x).ToList<InventoryItem>());
				}
			}
			return;
		}
	}

	// Token: 0x06002D8F RID: 11663 RVA: 0x00121638 File Offset: 0x0011F838
	private void UpdateHeaders()
	{
		UIInventory.FilterType filterType = this.inventoryTabs.CurrentCategory;
		if (filterType == UIInventory.FilterType.All && this.ScopeApplies && UIInventory.CurrentScope == UIInventory.InventoryScope.Bag)
		{
			filterType = UIInventory.FilterType.Bag;
		}
		string text = UIInventory.FilterLabels[filterType];
		int num = this.categoryCounts[(int)filterType];
		if (this.inventoryTabs.CurrentCategory == UIInventory.FilterType.All && this.ScopeApplies && UIInventory.CurrentScope == UIInventory.InventoryScope.AccountItems)
		{
			text = UIInventory.ScopeLabels[UIInventory.CurrentScope];
		}
		if (this.CurrentBank == 0)
		{
			this.TitleLabel.text = "Inventory";
		}
		else if (this.CurrentBank > 0)
		{
			this.TitleLabel.text = "Bank";
		}
		if (this.CurrentBank == -1)
		{
			if (filterType == UIInventory.FilterType.Bag)
			{
				this.InventorySizeLabel.text = string.Format("All Vaults Total ({0} / {1})", num, Session.MyPlayerData.CurrentBankVault * Session.MyPlayerData.BankSlots);
			}
			else
			{
				this.InventorySizeLabel.text = string.Format("{0} in All Vaults ({1})", text, num);
			}
		}
		else if (this.CurrentBank > 0)
		{
			if (filterType == UIInventory.FilterType.Bag)
			{
				this.InventorySizeLabel.text = string.Format("Vault {0} Total ({1} / {2})", this.CurrentBank, num, Session.MyPlayerData.BankSlots);
			}
			else
			{
				this.InventorySizeLabel.text = string.Format("{0} in Vault {1} ({2})", text, this.CurrentBank, num);
			}
		}
		else if (filterType == UIInventory.FilterType.Bag)
		{
			this.InventorySizeLabel.text = string.Format("Bag ({0} / {1})", num, Session.MyPlayerData.BagSlots);
		}
		else
		{
			if (filterType == UIInventory.FilterType.Equipped)
			{
				this.InventorySizeLabel.text = string.Format("{0} ({1}), Bag ({2} / {3})", new object[]
				{
					text,
					num,
					this.categoryCounts[24],
					Session.MyPlayerData.BagSlots
				});
			}
			if (this.CategoryTakesBagSpace(filterType) && (!this.ScopeApplies || UIInventory.CurrentScope != UIInventory.InventoryScope.AccountItems || filterType == UIInventory.FilterType.Equipped))
			{
				this.InventorySizeLabel.text = string.Format("{0} ({1}), Bag ({2} / {3})", new object[]
				{
					text,
					num,
					this.categoryCounts[24],
					Session.MyPlayerData.BagSlots
				});
			}
			else
			{
				this.InventorySizeLabel.text = string.Format("{0} ({1})", text, num);
			}
		}
		this.InventorySizeLabel.text = this.ScopePrefix() + this.InventorySizeLabel.text;
	}

	// Token: 0x06002D90 RID: 11664 RVA: 0x001218F7 File Offset: 0x0011FAF7
	private bool CategoryTakesBagSpace(UIInventory.FilterType category)
	{
		return category != UIInventory.FilterType.Pet && category != UIInventory.FilterType.TravelForm && category != UIInventory.FilterType.Tokens && category != UIInventory.FilterType.Fish && category != UIInventory.FilterType.Crystal;
	}

	// Token: 0x06002D91 RID: 11665 RVA: 0x00121918 File Offset: 0x0011FB18
	private void UpdateEquipBest(UIInventory.FilterType category)
	{
		if (this.AveragePower)
		{
			this.AveragePower.SetActive(false);
		}
		if (this.EquipBest)
		{
			this.EquipBest.SetActive(false);
		}
		if (category != UIInventory.FilterType.Equipped)
		{
			return;
		}
		this.AveragePower.SetActive(true);
		this.EquipBest.SetActive(true);
		this.AveragePower.transform.SetSiblingIndex(0);
		this.EquipBest.transform.SetSiblingIndex(1);
		this.EquipBest.GetComponent<UIButton>().isEnabled = !Session.MyPlayerData.AreBestItemsEquipped();
		this.GlowEquipBest.SetActive(!Session.MyPlayerData.AreBestItemsEquipped());
		this.averagePowerLabel.text = "Average Power " + Session.MyPlayerData.AverageItemPower.ToString();
		int num = Entities.Instance.me.Level * 20;
		bool enabled = Session.MyPlayerData.AverageItemPower < num;
		this.recommendedPowerLabel.text = "Recommended " + num.ToString() + "+";
		this.recommendedPowerLabel.enabled = enabled;
		this.PowerTable.Reposition();
	}

	// Token: 0x06002D92 RID: 11666 RVA: 0x00121A4C File Offset: 0x0011FC4C
	private void DisplayEquippedItems()
	{
		using (List<UIInventory.FilterType>.Enumerator enumerator = UIInventory.EquippedFilters.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				UIInventory.FilterType cat = enumerator.Current;
				List<InventoryItem> list = (from item in this.currentItems
				where item.IsEquipped && this.IsItemInCategory(item, cat) && this.IsInSearch(item)
				orderby item.IsStatEquip descending
				select item).ToList<InventoryItem>();
				bool flag;
				if (list.Count != 0)
				{
					flag = (list.All((InventoryItem i) => !i.IsStatEquip) && cat != UIInventory.FilterType.Pet);
				}
				else
				{
					flag = true;
				}
				if (flag && string.IsNullOrEmpty(this.search))
				{
					UIInventory.InventoryEntry inventoryEntry = new UIInventory.InventoryEntry();
					inventoryEntry.InvItem = null;
					inventoryEntry.EquipCategory = cat;
					this.displayedItems.Add(inventoryEntry);
				}
				if (list.Any<InventoryItem>())
				{
					foreach (InventoryItem invItem in list)
					{
						this.displayedItems.Add(new UIInventory.InventoryEntry(invItem));
					}
				}
			}
		}
		Dictionary<int, UIInventory.InventoryEntry> dictionary = this.displayedItems.Select((UIInventory.InventoryEntry d, int i) => new ValueTuple<UIInventory.InventoryEntry, int>(d, i)).ToDictionary(([TupleElementNames(new string[]
		{
			"d",
			"i"
		})] ValueTuple<UIInventory.InventoryEntry, int> k) => k.Item2, ([TupleElementNames(new string[]
		{
			"d",
			"i"
		})] ValueTuple<UIInventory.InventoryEntry, int> v) => v.Item1);
		this.itemPool.SetDataCache(dictionary, dictionary.Count, -80);
	}

	// Token: 0x06002D93 RID: 11667 RVA: 0x00121C58 File Offset: 0x0011FE58
	public static IEnumerable<InventoryItem> GetSortedItems(UIInventory.SortType sortType, IEnumerable<InventoryItem> items)
	{
		switch (sortType)
		{
		case UIInventory.SortType.MostRecentlyAdded:
			return from x in items
			orderby x.TransferID descending, x.CharItemID descending
			select x;
		case UIInventory.SortType.Newest:
			return from x in items
			orderby x.CharItemID descending
			select x;
		case UIInventory.SortType.Oldest:
			return from x in items
			orderby x.CharItemID
			select x;
		case UIInventory.SortType.AtoZ:
			return from x in items
			orderby x.Name
			select x;
		case UIInventory.SortType.ZtoA:
			return from x in items
			orderby x.Name descending
			select x;
		case UIInventory.SortType.PowerGreatestToLeast:
			return from x in items
			where ItemSlots.IsPowerSlot(x.EquipSlot) && !x.IsCosmetic
			orderby x.GetCombatPower() descending
			select x;
		case UIInventory.SortType.PowerLeastToGreatest:
			return from x in items
			where ItemSlots.IsPowerSlot(x.EquipSlot) && !x.IsCosmetic
			orderby x.GetCombatPower()
			select x;
		default:
			return null;
		}
	}

	// Token: 0x06002D94 RID: 11668 RVA: 0x00121E04 File Offset: 0x00120004
	private void DisplayCurrentItems()
	{
		this.CategorySelectLabel.text = UIInventory.FilterLabels[this.inventoryTabs.CurrentCategory];
		this.displayedItems.Clear();
		if (this.inventoryTabs.CurrentCategory == UIInventory.FilterType.Equipped)
		{
			this.DisplayEquippedItems();
			this.UpdateHeaders();
			return;
		}
		IEnumerable<InventoryItem> items = from x in this.currentItems
		where this.IsItemInCategory(x, this.inventoryTabs.CurrentCategory) && this.IsInSearch(x)
		select x;
		IEnumerable<InventoryItem> sortedItems = UIInventory.GetSortedItems(this.inventoryTabs.SortType, items);
		if (sortedItems != null && sortedItems.Any<InventoryItem>())
		{
			this.displayedItems = (from x in sortedItems
			select new UIInventory.InventoryEntry(x)).ToList<UIInventory.InventoryEntry>();
		}
		else
		{
			this.displayedItems = new List<UIInventory.InventoryEntry>();
		}
		Dictionary<int, UIInventory.InventoryEntry> dictionary = this.displayedItems.Select((UIInventory.InventoryEntry d, int i) => new ValueTuple<UIInventory.InventoryEntry, int>(d, i)).ToDictionary(([TupleElementNames(new string[]
		{
			"d",
			"i"
		})] ValueTuple<UIInventory.InventoryEntry, int> k) => k.Item2, ([TupleElementNames(new string[]
		{
			"d",
			"i"
		})] ValueTuple<UIInventory.InventoryEntry, int> v) => v.Item1);
		this.itemPool.SetDataCache(dictionary, dictionary.Count, 0);
		this.PooledScrollview.scrollView.InvalidateBounds();
		this.PooledScrollview.scrollView.UpdateScrollbars();
		this.UpdateHeaders();
	}

	// Token: 0x06002D95 RID: 11669 RVA: 0x00121F70 File Offset: 0x00120170
	private void OnFilterButtonClicked(UIInventory.FilterType category, UIInventory.SortType sortType, UIInventory.FilterType previousCategory)
	{
		if (category == UIInventory.FilterType.Equipped || previousCategory == UIInventory.FilterType.Equipped)
		{
			this.Refresh(true);
		}
		this.DisplayCurrentItems();
		this.PooledScrollview.scrollView.ResetPosition();
	}

	// Token: 0x06002D96 RID: 11670 RVA: 0x00121F97 File Offset: 0x00120197
	private void OnSortButtonClicked(UIInventory.SortType type)
	{
		this.PooledScrollview.scrollView.ResetPosition();
		this.DisplayCurrentItems();
	}

	// Token: 0x06002D97 RID: 11671 RVA: 0x00121FB0 File Offset: 0x001201B0
	private void OnItemClicked(UIItem selectedItem)
	{
		UIInventoryItem uiinventoryItem = selectedItem as UIInventoryItem;
		if (uiinventoryItem.Item == null)
		{
			this.inventoryTabs.SetCategoryAndRefreshTabs(uiinventoryItem.FilterType, UIInventory.SortType.Newest);
			this.Refresh(true);
			return;
		}
		if (this.selectedItems.Contains(selectedItem.Item as InventoryItem))
		{
			if (this is UIBankInventory && selectedItem.Selected && selectedItem.Item.HasPreview)
			{
				UIPreview.Show(selectedItem.Item);
				return;
			}
			if (this.uiInventoryItemDetail != null && this.uiInventoryItemDetail.Visible && selectedItem.Item.HasPreview)
			{
				UIPreview.Show(selectedItem.Item);
				return;
			}
		}
		else
		{
			if (this is UIBankInventory)
			{
				UIBankManager.Instance.DeselectAll();
			}
			this.SetSelectedItem(selectedItem as UIInventoryItem);
		}
	}

	// Token: 0x06002D98 RID: 11672 RVA: 0x0012207C File Offset: 0x0012027C
	public void DeselectAll()
	{
		this.selectedItems.Clear();
		foreach (GameObject gameObject in this.itemPool.PoolObjects)
		{
			gameObject.GetComponent<UIInventoryItem>().Selected = false;
		}
	}

	// Token: 0x06002D99 RID: 11673 RVA: 0x001220DC File Offset: 0x001202DC
	protected virtual void SetSelectedItem(UIInventoryItem selectedItem)
	{
		this.DeselectAll();
		this.selectedItems.Clear();
		InventoryItem item = selectedItem.Item as InventoryItem;
		this.selectedItems.Add(item);
		selectedItem.Selected = true;
		if (this.uiInventoryItemDetail != null)
		{
			this.uiInventoryItemDetail.LoadInventoryItem((InventoryItem)selectedItem.Item);
			if (selectedItem.Item.IsNew)
			{
				selectedItem.Item.IsNew = false;
			}
			selectedItem.IconNew.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002D9A RID: 11674 RVA: 0x00122168 File Offset: 0x00120368
	protected override void Destroy()
	{
		base.Destroy();
		UIInventoryTabs uiinventoryTabs = this.inventoryTabs;
		uiinventoryTabs.onFilterButtonClicked = (Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>)Delegate.Remove(uiinventoryTabs.onFilterButtonClicked, new Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>(this.OnFilterButtonClicked));
		UIInventoryTabs uiinventoryTabs2 = this.inventoryTabs;
		uiinventoryTabs2.onSortButtonClicked = (Action<UIInventory.SortType>)Delegate.Remove(uiinventoryTabs2.onSortButtonClicked, new Action<UIInventory.SortType>(this.OnSortButtonClicked));
		UIInventoryTabs uiinventoryTabs3 = this.inventoryTabs;
		uiinventoryTabs3.onScopeClicked = (Action<UIInventory.InventoryScope>)Delegate.Remove(uiinventoryTabs3.onScopeClicked, new Action<UIInventory.InventoryScope>(this.SetScope));
		UIInventory.Instance = null;
	}

	// Token: 0x06002D9B RID: 11675 RVA: 0x001221F6 File Offset: 0x001203F6
	protected override void Resume()
	{
		base.Resume();
		this.Refresh(true);
	}

	// Token: 0x06002D9C RID: 11676 RVA: 0x00122208 File Offset: 0x00120408
	public void SendEquipBest(GameObject go)
	{
		Player me = Entities.Instance.me;
		PlayerAssetController playerAssetController = (me != null) ? me.playerAssetController : null;
		if (playerAssetController != null && !Session.MyPlayerData.AreBestItemsEquipped())
		{
			playerAssetController.BeginEquipBestEmote();
		}
		Game.Instance.SendEquipBestRequest();
		this.Refresh(true);
	}

	// Token: 0x04002B65 RID: 11109
	public static readonly Dictionary<UIInventory.FilterType, string> FilterLabels = new Dictionary<UIInventory.FilterType, string>
	{
		{
			UIInventory.FilterType.All,
			"Inventory"
		},
		{
			UIInventory.FilterType.Equipped,
			"Equipped Items"
		},
		{
			UIInventory.FilterType.AllItems,
			"All Items"
		},
		{
			UIInventory.FilterType.Armor,
			"Armor"
		},
		{
			UIInventory.FilterType.Belt,
			"Belts"
		},
		{
			UIInventory.FilterType.Gloves,
			"Gloves"
		},
		{
			UIInventory.FilterType.Boots,
			"Boots"
		},
		{
			UIInventory.FilterType.Shoulders,
			"Shoulders"
		},
		{
			UIInventory.FilterType.Cape,
			"Capes"
		},
		{
			UIInventory.FilterType.Helm,
			"Helms"
		},
		{
			UIInventory.FilterType.Melee,
			"Melee Weapons"
		},
		{
			UIInventory.FilterType.Consumable,
			"Consumables"
		},
		{
			UIInventory.FilterType.Usable,
			"Usables"
		},
		{
			UIInventory.FilterType.TravelForm,
			"Travel Forms"
		},
		{
			UIInventory.FilterType.Pet,
			"Pet Collection"
		},
		{
			UIInventory.FilterType.Resources,
			"Resources"
		},
		{
			UIInventory.FilterType.Tokens,
			"Tokens"
		},
		{
			UIInventory.FilterType.Bow,
			"Bows"
		},
		{
			UIInventory.FilterType.Pistol,
			"Pistols"
		},
		{
			UIInventory.FilterType.FishingRod,
			"Fishing Rods"
		},
		{
			UIInventory.FilterType.AllWeapons,
			"All Weapons"
		},
		{
			UIInventory.FilterType.AllArmor,
			"All Armor"
		},
		{
			UIInventory.FilterType.Bag,
			"Bag"
		},
		{
			UIInventory.FilterType.Bobber,
			"Bobbers"
		},
		{
			UIInventory.FilterType.Fish,
			"Fish"
		},
		{
			UIInventory.FilterType.Crystal,
			"Travel Crystals"
		},
		{
			UIInventory.FilterType.Item,
			"Items"
		},
		{
			UIInventory.FilterType.Moment,
			"Moments"
		},
		{
			UIInventory.FilterType.CrossSkills,
			"Cross Skills"
		},
		{
			UIInventory.FilterType.PvpSkills,
			"Pvp Skills"
		},
		{
			UIInventory.FilterType.BaseSkills,
			"Base Skills"
		},
		{
			UIInventory.FilterType.BackAccessory,
			"Back Accessories"
		},
		{
			UIInventory.FilterType.HeroicSkills,
			"Heroic Skills"
		},
		{
			UIInventory.FilterType.SkinDecals,
			"Skin Decals"
		}
	};

	// Token: 0x04002B66 RID: 11110
	public static List<UIInventory.FilterType> EquippedFilters = new List<UIInventory.FilterType>
	{
		UIInventory.FilterType.Melee,
		UIInventory.FilterType.Bow,
		UIInventory.FilterType.Pistol,
		UIInventory.FilterType.Helm,
		UIInventory.FilterType.Shoulders,
		UIInventory.FilterType.Armor,
		UIInventory.FilterType.Gloves,
		UIInventory.FilterType.Cape,
		UIInventory.FilterType.Belt,
		UIInventory.FilterType.Boots,
		UIInventory.FilterType.Pet
	};

	// Token: 0x04002B67 RID: 11111
	public const int ScopeCount = 4;

	// Token: 0x04002B68 RID: 11112
	public static readonly Dictionary<UIInventory.InventoryScope, string> ScopeLabels = new Dictionary<UIInventory.InventoryScope, string>
	{
		{
			UIInventory.InventoryScope.All,
			"All"
		},
		{
			UIInventory.InventoryScope.Bag,
			"Bag"
		},
		{
			UIInventory.InventoryScope.Mine,
			"Char"
		},
		{
			UIInventory.InventoryScope.AccountItems,
			"Account"
		}
	};

	// Token: 0x04002B6B RID: 11115
	public List<InventoryItem> currentItems;

	// Token: 0x04002B6C RID: 11116
	public List<UIInventory.InventoryEntry> displayedItems = new List<UIInventory.InventoryEntry>();

	// Token: 0x04002B6D RID: 11117
	public UIInventoryItemDetail uiInventoryItemDetail;

	// Token: 0x04002B6E RID: 11118
	public GameObject AveragePower;

	// Token: 0x04002B6F RID: 11119
	public GameObject EquipBest;

	// Token: 0x04002B70 RID: 11120
	public GameObject GlowEquipBest;

	// Token: 0x04002B71 RID: 11121
	public UILabel CategorySelectLabel;

	// Token: 0x04002B72 RID: 11122
	public UILabel InventorySizeLabel;

	// Token: 0x04002B73 RID: 11123
	public UILabel TitleLabel;

	// Token: 0x04002B74 RID: 11124
	public UIInput SearchInput;

	// Token: 0x04002B75 RID: 11125
	public UILabel averagePowerLabel;

	// Token: 0x04002B76 RID: 11126
	public UILabel recommendedPowerLabel;

	// Token: 0x04002B77 RID: 11127
	public UIPooledScrollview PooledScrollview;

	// Token: 0x04002B78 RID: 11128
	public ScrollviewPool<UIInventory.InventoryEntry> itemPool = new ScrollviewPool<UIInventory.InventoryEntry>();

	// Token: 0x04002B79 RID: 11129
	public UITable PowerTable;

	// Token: 0x04002B7A RID: 11130
	public UIInventoryTabs inventoryTabs;

	// Token: 0x04002B7B RID: 11131
	public UIButton BuyBagSpaceBtn;

	// Token: 0x04002B7C RID: 11132
	public Action<List<int>> onRefreshItems;

	// Token: 0x04002B7D RID: 11133
	protected List<InventoryItem> selectedItems = new List<InventoryItem>();

	// Token: 0x04002B7E RID: 11134
	private string search;

	// Token: 0x04002B7F RID: 11135
	private EquipItemSlot EquipItemSlot;

	// Token: 0x04002B80 RID: 11136
	private List<int> categoryCounts = new List<int>();

	// Token: 0x04002B81 RID: 11137
	private bool setupDone;

	// Token: 0x04002B82 RID: 11138
	private Dictionary<long, HashSet<UIInventory.FilterType>> itemCategories = new Dictionary<long, HashSet<UIInventory.FilterType>>();

	// Token: 0x02000D32 RID: 3378
	public enum FilterType
	{
		// Token: 0x04004D6A RID: 19818
		All,
		// Token: 0x04004D6B RID: 19819
		Equipped,
		// Token: 0x04004D6C RID: 19820
		Melee,
		// Token: 0x04004D6D RID: 19821
		Wearable,
		// Token: 0x04004D6E RID: 19822
		Armor,
		// Token: 0x04004D6F RID: 19823
		Helm,
		// Token: 0x04004D70 RID: 19824
		Shoulders,
		// Token: 0x04004D71 RID: 19825
		Belt,
		// Token: 0x04004D72 RID: 19826
		Cape,
		// Token: 0x04004D73 RID: 19827
		Gloves,
		// Token: 0x04004D74 RID: 19828
		Boots,
		// Token: 0x04004D75 RID: 19829
		Consumable,
		// Token: 0x04004D76 RID: 19830
		AllItems,
		// Token: 0x04004D77 RID: 19831
		LootBox,
		// Token: 0x04004D78 RID: 19832
		Usable,
		// Token: 0x04004D79 RID: 19833
		TravelForm,
		// Token: 0x04004D7A RID: 19834
		Pet,
		// Token: 0x04004D7B RID: 19835
		Resources,
		// Token: 0x04004D7C RID: 19836
		Tokens,
		// Token: 0x04004D7D RID: 19837
		FishingRod,
		// Token: 0x04004D7E RID: 19838
		Bow,
		// Token: 0x04004D7F RID: 19839
		Pistol,
		// Token: 0x04004D80 RID: 19840
		AllWeapons,
		// Token: 0x04004D81 RID: 19841
		AllArmor,
		// Token: 0x04004D82 RID: 19842
		Bag,
		// Token: 0x04004D83 RID: 19843
		Bobber,
		// Token: 0x04004D84 RID: 19844
		Fish,
		// Token: 0x04004D85 RID: 19845
		Crystal,
		// Token: 0x04004D86 RID: 19846
		Item,
		// Token: 0x04004D87 RID: 19847
		Moment,
		// Token: 0x04004D88 RID: 19848
		Furniture,
		// Token: 0x04004D89 RID: 19849
		Structure,
		// Token: 0x04004D8A RID: 19850
		WallDecor,
		// Token: 0x04004D8B RID: 19851
		Lighting,
		// Token: 0x04004D8C RID: 19852
		FloorDecor,
		// Token: 0x04004D8D RID: 19853
		Statue,
		// Token: 0x04004D8E RID: 19854
		Plants,
		// Token: 0x04004D8F RID: 19855
		Miscellaneous,
		// Token: 0x04004D90 RID: 19856
		PvpSkills,
		// Token: 0x04004D91 RID: 19857
		CrossSkills,
		// Token: 0x04004D92 RID: 19858
		BaseSkills,
		// Token: 0x04004D93 RID: 19859
		BackAccessory,
		// Token: 0x04004D94 RID: 19860
		HeroicSkills,
		// Token: 0x04004D95 RID: 19861
		SkinDecals
	}

	// Token: 0x02000D33 RID: 3379
	public enum SortType
	{
		// Token: 0x04004D97 RID: 19863
		MostRecentlyAdded,
		// Token: 0x04004D98 RID: 19864
		Newest,
		// Token: 0x04004D99 RID: 19865
		Oldest,
		// Token: 0x04004D9A RID: 19866
		AtoZ,
		// Token: 0x04004D9B RID: 19867
		ZtoA,
		// Token: 0x04004D9C RID: 19868
		PowerGreatestToLeast,
		// Token: 0x04004D9D RID: 19869
		PowerLeastToGreatest
	}

	// Token: 0x02000D34 RID: 3380
	public class InventoryEntry
	{
		// Token: 0x06004AFC RID: 19196 RVA: 0x001C7BF4 File Offset: 0x001C5DF4
		public InventoryEntry(InventoryItem invItem)
		{
			this.InvItem = invItem;
		}

		// Token: 0x06004AFD RID: 19197 RVA: 0x001C7C03 File Offset: 0x001C5E03
		public InventoryEntry()
		{
		}

		// Token: 0x04004D9E RID: 19870
		public InventoryItem InvItem;

		// Token: 0x04004D9F RID: 19871
		public UIInventory.FilterType EquipCategory;
	}

	// Token: 0x02000D35 RID: 3381
	public enum InventoryScope
	{
		// Token: 0x04004DA1 RID: 19873
		All,
		// Token: 0x04004DA2 RID: 19874
		Bag,
		// Token: 0x04004DA3 RID: 19875
		Mine,
		// Token: 0x04004DA4 RID: 19876
		AccountItems
	}
}
