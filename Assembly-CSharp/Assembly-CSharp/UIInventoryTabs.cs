using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000758 RID: 1880
public class UIInventoryTabs : MonoBehaviour
{
	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x06003673 RID: 13939 RVA: 0x0017E7A0 File Offset: 0x0017C9A0
	public UIInventory.FilterType CurrentCategory
	{
		get
		{
			if (this.SubCategory != null)
			{
				return this.SubCategory.Value;
			}
			return this.MainCategory;
		}
	}

	// Token: 0x17000519 RID: 1305
	// (get) Token: 0x06003674 RID: 13940 RVA: 0x0017E7C1 File Offset: 0x0017C9C1
	// (set) Token: 0x06003675 RID: 13941 RVA: 0x0017E7C9 File Offset: 0x0017C9C9
	public UIInventory.SortType SortType
	{
		get
		{
			return this.sortType;
		}
		private set
		{
			this.sortType = value;
		}
	}

	// Token: 0x06003676 RID: 13942 RVA: 0x0017E7D4 File Offset: 0x0017C9D4
	public void Init(List<InventoryItem> iItems, List<UIInventory.FilterType> disabledSubCategories = null)
	{
		if (this.initialized)
		{
			return;
		}
		this.inventoryTabs = base.GetComponentsInChildren<UIInventoryCategory>().ToList<UIInventoryCategory>();
		if (this.initialCategoryIsSub)
		{
			this.MainCategory = this.initialMainCategory;
			this.SubCategory = new UIInventory.FilterType?(this.initialMainCategory);
			this.SortType = this.initialSort;
			Session.MyPlayerData.InventoryTabsRecords[this.Name] = new InventoryTabsRecord(this.MainCategory, this.SubCategory, this.SortType);
		}
		else
		{
			if (iItems != null)
			{
				if ((from x in iItems
				where x.IsNew
				select x).Any<InventoryItem>())
				{
					this.MainCategory = this.initialMainCategory;
					this.SubCategory = null;
					this.SortType = this.initialSort;
					Session.MyPlayerData.InventoryTabsRecords[this.Name] = new InventoryTabsRecord(this.MainCategory, this.SubCategory, this.SortType);
					goto IL_1AD;
				}
			}
			InventoryTabsRecord inventoryTabsRecord;
			if (Session.MyPlayerData.InventoryTabsRecords.TryGetValue(this.Name, out inventoryTabsRecord))
			{
				this.MainCategory = inventoryTabsRecord.MainCategory;
				this.SortType = inventoryTabsRecord.SortType;
				if (inventoryTabsRecord.IsMainCategory)
				{
					this.SubCategory = null;
				}
				else
				{
					this.SubCategory = new UIInventory.FilterType?(inventoryTabsRecord.SubCategory);
				}
			}
			else
			{
				this.MainCategory = this.initialMainCategory;
				this.SubCategory = null;
				this.SortType = this.initialSort;
				Session.MyPlayerData.InventoryTabsRecords[this.Name] = new InventoryTabsRecord(this.MainCategory, this.SubCategory, this.SortType);
			}
		}
		IL_1AD:
		foreach (UIInventoryCategory uiinventoryCategory in this.inventoryTabs)
		{
			uiinventoryCategory.onSortClicked = (Action<UIInventory.SortType>)Delegate.Combine(uiinventoryCategory.onSortClicked, new Action<UIInventory.SortType>(this.OnSortButtonClicked));
			uiinventoryCategory.onFilterClicked = (Action<UIInventory.FilterType, bool>)Delegate.Combine(uiinventoryCategory.onFilterClicked, new Action<UIInventory.FilterType, bool>(this.OnFilterButtonClicked));
			uiinventoryCategory.onScopeClicked = (Action<UIInventory.InventoryScope>)Delegate.Combine(uiinventoryCategory.onScopeClicked, new Action<UIInventory.InventoryScope>(this.OnScopeButtonClicked));
			uiinventoryCategory.Init(this, disabledSubCategories);
		}
		this.RefreshFilterPanel();
		this.initialized = true;
	}

	// Token: 0x06003677 RID: 13943 RVA: 0x0017EA48 File Offset: 0x0017CC48
	public void SetSortType(UIInventory.SortType sortType)
	{
		this.SortType = sortType;
		this.RefreshFilterPanel();
	}

	// Token: 0x06003678 RID: 13944 RVA: 0x0017EA58 File Offset: 0x0017CC58
	public void SetCategoryAndRefreshTabs(UIInventory.FilterType filterType, UIInventory.SortType sortType)
	{
		UIInventory.FilterType? filterType2 = null;
		UIInventory.FilterType? filterType3 = null;
		using (List<UIInventoryCategory>.Enumerator enumerator = this.inventoryTabs.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.mainCategory.ItemCategory == filterType)
				{
					filterType2 = new UIInventory.FilterType?(filterType);
					break;
				}
			}
		}
		if (filterType2 == null)
		{
			foreach (UIInventoryCategory uiinventoryCategory in this.inventoryTabs)
			{
				foreach (UIInventoryCategory.SubcategoryEntry subcategoryEntry in uiinventoryCategory.subCategories)
				{
					if (subcategoryEntry.ItemCategory == filterType)
					{
						filterType2 = new UIInventory.FilterType?(uiinventoryCategory.mainCategory.ItemCategory);
						filterType3 = new UIInventory.FilterType?(subcategoryEntry.ItemCategory);
						break;
					}
				}
			}
		}
		this.MainCategory = filterType2.Value;
		UIInventory.FilterType? filterType4 = filterType3;
		this.SubCategory = ((filterType4 != null) ? filterType4 : null);
		this.RefreshFilterPanel();
	}

	// Token: 0x06003679 RID: 13945 RVA: 0x0017EBAC File Offset: 0x0017CDAC
	private void RefreshFilterPanel()
	{
		foreach (UIInventoryCategory uiinventoryCategory in this.inventoryTabs)
		{
			if (uiinventoryCategory.mainCategory.ItemCategory == this.MainCategory)
			{
				UIInventory.SortType sortType = uiinventoryCategory.Show(this.SubCategory, this.SortType);
				if (sortType != this.SortType)
				{
					this.SortType = sortType;
				}
			}
			else
			{
				uiinventoryCategory.Hide();
			}
		}
	}

	// Token: 0x0600367A RID: 13946 RVA: 0x0017EC38 File Offset: 0x0017CE38
	public void RefreshCategoryCounts(List<int> categoryCounts, HashSet<UIInventory.FilterType> categoriesContainingNew)
	{
		foreach (UIInventoryCategory uiinventoryCategory in this.inventoryTabs)
		{
			uiinventoryCategory.UpdateCategoryItemCount(categoryCounts, categoriesContainingNew);
		}
	}

	// Token: 0x0600367B RID: 13947 RVA: 0x0017EC8C File Offset: 0x0017CE8C
	public void RefreshScopeState(UIInventory.InventoryScope scope, int[] scopeCounts)
	{
		foreach (UIInventoryCategory uiinventoryCategory in this.inventoryTabs)
		{
			uiinventoryCategory.UpdateScope(scope, scopeCounts);
		}
	}

	// Token: 0x0600367C RID: 13948 RVA: 0x0017ECE0 File Offset: 0x0017CEE0
	private void OnScopeButtonClicked(UIInventory.InventoryScope scope)
	{
		Action<UIInventory.InventoryScope> action = this.onScopeClicked;
		if (action == null)
		{
			return;
		}
		action(scope);
	}

	// Token: 0x0600367D RID: 13949 RVA: 0x0017ECF4 File Offset: 0x0017CEF4
	private void UpdateRecord()
	{
		InventoryTabsRecord inventoryTabsRecord;
		if (Session.MyPlayerData.InventoryTabsRecords.TryGetValue(this.Name, out inventoryTabsRecord))
		{
			inventoryTabsRecord.Update(this.MainCategory, this.SubCategory, this.SortType);
			return;
		}
		Debug.LogError("Inventory tabs error: Tried to update a non-existent record (invalid key)");
	}

	// Token: 0x0600367E RID: 13950 RVA: 0x0017ED3D File Offset: 0x0017CF3D
	private void OnSortButtonClicked(UIInventory.SortType sortType)
	{
		this.SortType = sortType;
		this.UpdateRecord();
		Action<UIInventory.SortType> action = this.onSortButtonClicked;
		if (action == null)
		{
			return;
		}
		action(sortType);
	}

	// Token: 0x0600367F RID: 13951 RVA: 0x0017ED60 File Offset: 0x0017CF60
	private void OnFilterButtonClicked(UIInventory.FilterType filterType, bool isMainButton)
	{
		UIInventory.FilterType currentCategory = this.CurrentCategory;
		if (isMainButton)
		{
			this.MainCategory = filterType;
			this.SubCategory = null;
		}
		else
		{
			this.SubCategory = new UIInventory.FilterType?(filterType);
		}
		this.RefreshFilterPanel();
		this.UpdateRecord();
		Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType> action = this.onFilterButtonClicked;
		if (action == null)
		{
			return;
		}
		action(filterType, this.SortType, currentCategory);
	}

	// Token: 0x04003462 RID: 13410
	public string Name;

	// Token: 0x04003463 RID: 13411
	public UIInventory.FilterType initialMainCategory;

	// Token: 0x04003464 RID: 13412
	private UIInventory.SortType initialSort;

	// Token: 0x04003465 RID: 13413
	public Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType> onFilterButtonClicked;

	// Token: 0x04003466 RID: 13414
	public Action<UIInventory.SortType> onSortButtonClicked;

	// Token: 0x04003467 RID: 13415
	public Action<UIInventory.InventoryScope> onScopeClicked;

	// Token: 0x04003468 RID: 13416
	public Transform WindowBottomLeftCorner;

	// Token: 0x04003469 RID: 13417
	public bool initialCategoryIsSub;

	// Token: 0x0400346A RID: 13418
	private UIInventory.SortType sortType;

	// Token: 0x0400346B RID: 13419
	private UIInventory.FilterType MainCategory;

	// Token: 0x0400346C RID: 13420
	private UIInventory.FilterType? SubCategory;

	// Token: 0x0400346D RID: 13421
	private List<UIInventoryCategory> inventoryTabs;

	// Token: 0x0400346E RID: 13422
	private bool initialized;
}
