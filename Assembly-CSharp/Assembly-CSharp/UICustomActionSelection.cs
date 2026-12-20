using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.UI;
using UnityEngine;

// Token: 0x02000661 RID: 1633
public class UICustomActionSelection : UIWindow
{
	// Token: 0x140000D3 RID: 211
	// (add) Token: 0x06002A8C RID: 10892 RVA: 0x000F9950 File Offset: 0x000F7B50
	// (remove) Token: 0x06002A8D RID: 10893 RVA: 0x000F9984 File Offset: 0x000F7B84
	public static event Action CustomActionSelectionOpened;

	// Token: 0x06002A8E RID: 10894 RVA: 0x000F99B8 File Offset: 0x000F7BB8
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClear.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClearSlotClicked));
		UIActionBar actionBar = UIGame.Instance.ActionBar;
		actionBar.SwapPressed = (Action)Delegate.Combine(actionBar.SwapPressed, new Action(this.OnSwapPressed));
	}

	// Token: 0x06002A8F RID: 10895 RVA: 0x000F9A24 File Offset: 0x000F7C24
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClear.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClearSlotClicked));
		UIActionBar actionBar = UIGame.Instance.ActionBar;
		actionBar.SwapPressed = (Action)Delegate.Remove(actionBar.SwapPressed, new Action(this.OnSwapPressed));
	}

	// Token: 0x06002A90 RID: 10896 RVA: 0x000F9A90 File Offset: 0x000F7C90
	public static void Load(ActionBar.ActionSlotNumber slotNumber)
	{
		if (UICustomActionSelection.instance == null)
		{
			UIWindow.ClearWindows();
			UICustomActionSelection.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/CustomActionSelection"), UIManager.Instance.transform).GetComponent<UICustomActionSelection>();
			UICustomActionSelection.instance.slotNumber = slotNumber;
			UICustomActionSelection.instance.Init();
			return;
		}
		UICustomActionSelection.instance.slotNumber = slotNumber;
		UICustomActionSelection.instance.Refresh();
	}

	// Token: 0x06002A91 RID: 10897 RVA: 0x000F9B00 File Offset: 0x000F7D00
	protected override void Init()
	{
		base.Init();
		this.container = this.actionPrefab.transform.parent;
		this.actionItems = new List<UICustomActionListItem>();
		this.actionPool = new ObjectPool<GameObject>(this.actionPrefab, 0);
		this.actionPrefab.SetActive(false);
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		List<UIInventory.FilterType> list = new List<UIInventory.FilterType>();
		if (Game.Instance.AreaData.PvpType == PvpType.None)
		{
			list.Add(UIInventory.FilterType.PvpSkills);
		}
		else
		{
			list.Add(UIInventory.FilterType.Crystal);
			list.Add(UIInventory.FilterType.Item);
			list.Add(UIInventory.FilterType.Consumable);
		}
		this.inventoryTabs.Init(null, list);
		UIInventoryTabs uiinventoryTabs = this.inventoryTabs;
		uiinventoryTabs.onFilterButtonClicked = (Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>)Delegate.Combine(uiinventoryTabs.onFilterButtonClicked, new Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>(this.OnFilterClick));
		UIInventoryTabs uiinventoryTabs2 = this.inventoryTabs;
		uiinventoryTabs2.onSortButtonClicked = (Action<UIInventory.SortType>)Delegate.Combine(uiinventoryTabs2.onSortButtonClicked, new Action<UIInventory.SortType>(this.OnSortClick));
		Action customActionSelectionOpened = UICustomActionSelection.CustomActionSelectionOpened;
		if (customActionSelectionOpened != null)
		{
			customActionSelectionOpened();
		}
		this.Refresh();
	}

	// Token: 0x06002A92 RID: 10898 RVA: 0x000F9C2D File Offset: 0x000F7E2D
	private void OnFilterClick(UIInventory.FilterType filterType, UIInventory.SortType sortType, UIInventory.FilterType previousFilterType)
	{
		this.filterType = filterType;
		this.sortType = sortType;
		this.Refresh();
	}

	// Token: 0x06002A93 RID: 10899 RVA: 0x000F9C43 File Offset: 0x000F7E43
	private void OnSortClick(UIInventory.SortType sortType)
	{
		this.sortType = sortType;
		this.Refresh();
	}

	// Token: 0x06002A94 RID: 10900 RVA: 0x000F9C52 File Offset: 0x000F7E52
	private void OnCloseClick(GameObject go)
	{
		UIGame.Instance.ActionBar.ToggleSwap();
	}

	// Token: 0x06002A95 RID: 10901 RVA: 0x000F9C63 File Offset: 0x000F7E63
	private void OnSwapPressed()
	{
		if (!UIGame.Instance.ActionBar.IsSwapActive)
		{
			this.Close();
		}
	}

	// Token: 0x06002A96 RID: 10902 RVA: 0x000F9C7C File Offset: 0x000F7E7C
	private void OnClearSlotClicked(GameObject go)
	{
		Session.MyPlayerData.EquipSpellToActionBar(0, this.slotNumber);
	}

	// Token: 0x06002A97 RID: 10903 RVA: 0x000F9C90 File Offset: 0x000F7E90
	private void OnItemClick(UIItem uiItem)
	{
		UICustomActionListItem uicustomActionListItem = uiItem as UICustomActionListItem;
		if (uicustomActionListItem != null)
		{
			IUIItem item = uicustomActionListItem.item;
			SpellTemplate spellTemplate = item as SpellTemplate;
			if (spellTemplate == null)
			{
				InventoryItem inventoryItem = item as InventoryItem;
				if (inventoryItem == null)
				{
					return;
				}
				Session.MyPlayerData.EquipItemToActionBar(inventoryItem, this.slotNumber);
			}
			else
			{
				if (Entities.Instance.me.serverState == Entity.State.InCombat)
				{
					Notification.ShowWarning("Cannot swap during combat", 3f);
					return;
				}
				Session.MyPlayerData.EquipSpellToActionBar(spellTemplate.ID, this.slotNumber);
				return;
			}
		}
	}

	// Token: 0x06002A98 RID: 10904 RVA: 0x000F9D10 File Offset: 0x000F7F10
	public void Refresh()
	{
		foreach (UICustomActionListItem uicustomActionListItem in this.actionItems)
		{
			uicustomActionListItem.Clicked -= this.OnItemClick;
			uicustomActionListItem.gameObject.transform.SetAsLastSibling();
			this.actionPool.Release(uicustomActionListItem.gameObject);
		}
		this.actionItems.Clear();
		this.PopulateCustomActions();
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		if (this.filterType == UIInventory.FilterType.All)
		{
			this.lblTitle.text = "Equip to slot";
		}
		else
		{
			this.lblTitle.text = UIInventory.FilterLabels[this.filterType];
		}
		if (!UIGame.Instance.ActionBar.IsSwapActive)
		{
			UIGame.Instance.ActionBar.ToggleSwap();
		}
		foreach (UICustomActionItem uicustomActionItem in UIGame.Instance.ActionBar.customButtons)
		{
			uicustomActionItem.ChangeSwapState(uicustomActionItem.SlotNumber == this.slotNumber, false);
		}
	}

	// Token: 0x06002A99 RID: 10905 RVA: 0x000F9E74 File Offset: 0x000F8074
	private void PopulatePvpSkills()
	{
		if (Game.Instance.AreaData.PvpType == PvpType.None)
		{
			return;
		}
		foreach (SpellTemplate spellT in SpellTemplates.GetPvpActions())
		{
			this.AddItemToList().SetSpellInfo(spellT, this.ToolTipPosition);
		}
	}

	// Token: 0x06002A9A RID: 10906 RVA: 0x000F9EE4 File Offset: 0x000F80E4
	private void PopulateCrossSkills()
	{
		foreach (SpellTemplate spellT2 in Session.MyPlayerData.UnlockedCrossSkillIDs.Select(new Func<int, SpellTemplate>(SpellTemplates.GetBaseSpell)).OrderBy(delegate(SpellTemplate spellT)
		{
			CombatClass combatClass = Session.MyPlayerData.combatClassList.FirstOrDefault((CombatClass c) => c.CrossSkillID == spellT.ID);
			if (combatClass == null)
			{
				return null;
			}
			return new int?(combatClass.SortOrder);
		}).ToList<SpellTemplate>())
		{
			this.AddItemToList().SetSpellInfo(spellT2, this.ToolTipPosition);
		}
	}

	// Token: 0x06002A9B RID: 10907 RVA: 0x000F9F80 File Offset: 0x000F8180
	private void PopulateBaseSkills()
	{
		foreach (SpellTemplate spellT in SpellTemplates.GetBaseActions())
		{
			this.AddItemToList().SetSpellInfo(spellT, this.ToolTipPosition);
		}
	}

	// Token: 0x06002A9C RID: 10908 RVA: 0x000F9FE0 File Offset: 0x000F81E0
	private void PopulateHeroicSkills()
	{
		foreach (SpellTemplate spellTemplate in SpellTemplates.GetHeroicSkills())
		{
			if (Session.MyPlayerData.HasBadgeID(spellTemplate.heroicSkillBadgeID))
			{
				this.AddItemToList().SetSpellInfo(spellTemplate, this.ToolTipPosition);
			}
		}
	}

	// Token: 0x06002A9D RID: 10909 RVA: 0x000FA050 File Offset: 0x000F8250
	private void PopulateCustomActions()
	{
		switch (this.filterType)
		{
		case UIInventory.FilterType.PvpSkills:
			this.PopulatePvpSkills();
			return;
		case UIInventory.FilterType.CrossSkills:
			this.PopulateCrossSkills();
			return;
		case UIInventory.FilterType.BaseSkills:
			this.PopulateBaseSkills();
			return;
		case UIInventory.FilterType.HeroicSkills:
			this.PopulateHeroicSkills();
			return;
		}
		List<InventoryItem> list;
		if (Game.Instance.AreaData.PvpType == PvpType.None)
		{
			list = (from item in Session.MyPlayerData.items
			where item.IsUsable
			select item).ToList<InventoryItem>();
		}
		else
		{
			list = (from item in Session.MyPlayerData.items
			where item.IsTravelForm
			select item).ToList<InventoryItem>();
		}
		list = (from x in list
		where UIInventory.GetCategoriesForItem(x).Contains(this.filterType)
		select x).ToList<InventoryItem>();
		list = UIInventory.GetSortedItems(this.sortType, list).ToList<InventoryItem>();
		foreach (InventoryItem item2 in list)
		{
			this.AddItemToList().SetItemInfo(item2, this.ToolTipPosition);
		}
		if (this.filterType == UIInventory.FilterType.All)
		{
			if (Game.Instance.AreaData.PvpType != PvpType.None)
			{
				this.PopulatePvpSkills();
			}
			this.PopulateHeroicSkills();
			this.PopulateCrossSkills();
			this.PopulateBaseSkills();
		}
	}

	// Token: 0x06002A9E RID: 10910 RVA: 0x000FA1C4 File Offset: 0x000F83C4
	private UICustomActionListItem AddItemToList()
	{
		GameObject gameObject = this.actionPool.Get();
		gameObject.transform.SetParent(this.container, false);
		gameObject.SetActive(true);
		UICustomActionListItem componentInChildren = gameObject.GetComponentInChildren<UICustomActionListItem>();
		this.actionItems.Add(componentInChildren);
		componentInChildren.Clicked += this.OnItemClick;
		return componentInChildren;
	}

	// Token: 0x04002856 RID: 10326
	public Transform ToolTipPosition;

	// Token: 0x04002857 RID: 10327
	private static UICustomActionSelection instance;

	// Token: 0x04002858 RID: 10328
	public UILabel lblTitle;

	// Token: 0x04002859 RID: 10329
	public UIButton btnClose;

	// Token: 0x0400285A RID: 10330
	public UIButton btnClear;

	// Token: 0x0400285B RID: 10331
	public GameObject actionPrefab;

	// Token: 0x0400285C RID: 10332
	public UIInventoryTabs inventoryTabs;

	// Token: 0x0400285D RID: 10333
	public UIGrid CategoryGrid;

	// Token: 0x0400285E RID: 10334
	private Transform container;

	// Token: 0x0400285F RID: 10335
	private List<UICustomActionListItem> actionItems;

	// Token: 0x04002860 RID: 10336
	private ObjectPool<GameObject> actionPool;

	// Token: 0x04002861 RID: 10337
	private ActionBar.ActionSlotNumber slotNumber;

	// Token: 0x04002862 RID: 10338
	private UIInventory.SortType sortType = UIInventory.SortType.Newest;

	// Token: 0x04002863 RID: 10339
	private UIInventory.FilterType filterType;
}
