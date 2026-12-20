using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000754 RID: 1876
public class UIInventoryCategory : MonoBehaviour
{
	// Token: 0x0600364E RID: 13902 RVA: 0x0017D6F4 File Offset: 0x0017B8F4
	public void Init(UIInventoryTabs inventoryTabs, List<UIInventory.FilterType> disabledSubCategories = null)
	{
		if (this.initialized)
		{
			return;
		}
		this.inventoryTabs = inventoryTabs;
		this.subscribedFuncs.Clear();
		if (disabledSubCategories != null)
		{
			IEnumerable<UIInventoryCategory.SubcategoryEntry> enumerable = from x in this.subCategories
			where disabledSubCategories.Contains(x.ItemCategory)
			select x;
			foreach (UIInventoryCategory.SubcategoryEntry subcategoryEntry in enumerable)
			{
				subcategoryEntry.ItemCategoryButton.Disable();
			}
			this.subCategories = this.subCategories.Except(enumerable).ToList<UIInventoryCategory.SubcategoryEntry>();
			this.SubCategoryGrid.Reposition();
		}
		if (this.subCategories != null)
		{
			for (int i = 0; i < this.subCategories.Count; i++)
			{
				int categoryIndex = i;
				UIEventListener.VoidDelegate voidDelegate = delegate(GameObject go)
				{
					this.OnSubCategoryClicked(categoryIndex);
				};
				this.subscribedFuncs.Add(voidDelegate);
				UIEventListener uieventListener = UIEventListener.Get(this.subCategories[i].ItemCategoryButton.Button.gameObject);
				uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, voidDelegate);
			}
		}
		UIEventListener uieventListener2 = UIEventListener.Get(this.mainCategory.ItemCategoryButton.Button.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnMainCategoryClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.ShowHideSortsBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onShowHideSortsClicked));
		this.mainTextureDefault = ((this.mainCategory.ItemCategoryButton.Texture != null) ? this.mainCategory.ItemCategoryButton.Texture.mainTexture : null);
		this.mainLabelDefault = ((this.label != null) ? this.label.text : "");
		this.scopeFuncs.Clear();
		this.scopeTooltipFuncs.Clear();
		for (int j = 0; j < this.scopeButtons.Count; j++)
		{
			UIInventory.InventoryScope scope = this.scopeButtons[j].Scope;
			UIEventListener.VoidDelegate voidDelegate2 = delegate(GameObject go)
			{
				Action<UIInventory.InventoryScope> action = this.onScopeClicked;
				if (action == null)
				{
					return;
				}
				action(scope);
			};
			UIEventListener.BoolDelegate boolDelegate = delegate(GameObject go, bool show)
			{
				this.OnScopeTooltip(scope, show);
			};
			this.scopeFuncs.Add(voidDelegate2);
			this.scopeTooltipFuncs.Add(boolDelegate);
			UIEventListener uieventListener4 = UIEventListener.Get(this.scopeButtons[j].Button.Button.gameObject);
			uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, voidDelegate2);
			uieventListener4.onTooltip = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener4.onTooltip, boolDelegate);
		}
		foreach (UISortButton uisortButton in this.sortButtons)
		{
			uisortButton.onResetAll = (Action)Delegate.Combine(uisortButton.onResetAll, new Action(this.OnResetAllSortButtons));
			uisortButton.onClick = (Action<UIInventory.SortType>)Delegate.Combine(uisortButton.onClick, new Action<UIInventory.SortType>(this.OnSortButtonClicked));
			uisortButton.Init();
		}
		this.initialFilterSortPanelYPosition = this.FilterSortPanel.transform.position.y;
	}

	// Token: 0x0600364F RID: 13903 RVA: 0x0017DA78 File Offset: 0x0017BC78
	private void UpdateNewIcon(UIButton btn, bool isNew)
	{
	}

	// Token: 0x06003650 RID: 13904 RVA: 0x0017DA7A File Offset: 0x0017BC7A
	private void UpdateLabel(UILabel label, bool isGrayedOut)
	{
		if (isGrayedOut)
		{
			label.color = Color.gray;
			return;
		}
		label.color = Color.white;
	}

	// Token: 0x06003651 RID: 13905 RVA: 0x0017DA96 File Offset: 0x0017BC96
	private void UpdateColor(UIInventoryCategoryButton btn, bool isGrayedOut)
	{
		if (isGrayedOut)
		{
			btn.Texture.material = this.grayOutMaterial;
			return;
		}
		btn.Texture.material = null;
	}

	// Token: 0x06003652 RID: 13906 RVA: 0x0017DABC File Offset: 0x0017BCBC
	public void UpdateCategoryItemCount(List<int> itemCategoryCounts, HashSet<UIInventory.FilterType> categoriesContainingNew)
	{
		this.UpdateColor(this.mainCategory.ItemCategoryButton, itemCategoryCounts[(int)this.mainCategory.ItemCategory] == 0);
		this.UpdateLabel(this.label, itemCategoryCounts[(int)this.mainCategory.ItemCategory] == 0);
		for (int i = 0; i < this.subCategories.Count; i++)
		{
			this.UpdateColor(this.subCategories[i].ItemCategoryButton, itemCategoryCounts[(int)this.subCategories[i].ItemCategory] == 0);
		}
	}

	// Token: 0x06003653 RID: 13907 RVA: 0x0017DB58 File Offset: 0x0017BD58
	private void OnMainCategoryClicked(GameObject go)
	{
		this.glow.SetActive(false);
		this.mainGlow.SetActive(true);
		Action<UIInventory.FilterType, bool> action = this.onFilterClicked;
		if (action != null)
		{
			action(this.mainCategory.ItemCategory, true);
		}
		this.FilterSortPanel.SetActive(true);
	}

	// Token: 0x06003654 RID: 13908 RVA: 0x0017DBA8 File Offset: 0x0017BDA8
	public void UpdateScope(UIInventory.InventoryScope scope, int[] scopeCounts)
	{
		if (this.scopeButtons.Count == 0)
		{
			return;
		}
		UIInventoryCategory.ScopeEntry scopeEntry = null;
		foreach (UIInventoryCategory.ScopeEntry scopeEntry2 in this.scopeButtons)
		{
			if (scopeEntry2.Scope == scope)
			{
				scopeEntry = scopeEntry2;
			}
			bool isGrayedOut = scopeEntry2.Scope != UIInventory.InventoryScope.All && scopeCounts != null && scopeEntry2.Scope < (UIInventory.InventoryScope)scopeCounts.Length && scopeCounts[(int)scopeEntry2.Scope] == 0;
			this.UpdateColor(scopeEntry2.Button, isGrayedOut);
		}
		if (this.mainCategory.ItemCategoryButton.Texture != null)
		{
			this.mainCategory.ItemCategoryButton.Texture.mainTexture = ((scopeEntry != null && scope != UIInventory.InventoryScope.All && scopeEntry.Button.Texture != null) ? scopeEntry.Button.Texture.mainTexture : this.mainTextureDefault);
		}
		if (this.label != null)
		{
			this.label.text = ((scope == UIInventory.InventoryScope.All) ? this.mainLabelDefault : UIInventory.ScopeLabels[scope]);
		}
		this.PlaceScopeGlow(scopeEntry);
	}

	// Token: 0x06003655 RID: 13909 RVA: 0x0017DCD8 File Offset: 0x0017BED8
	private void PlaceScopeGlow(UIInventoryCategory.ScopeEntry current)
	{
		if (current == null || !this.FilterSortPanel.activeSelf)
		{
			return;
		}
		this.glow.transform.SetParent(current.Button.Button.transform, false);
		this.glow.SetActive(true);
	}

	// Token: 0x06003656 RID: 13910 RVA: 0x0017DD18 File Offset: 0x0017BF18
	private void OnScopeTooltip(UIInventory.InventoryScope scope, bool show)
	{
		if (!show)
		{
			Tooltip.Hide();
			return;
		}
		string tooltipText;
		switch (scope)
		{
		case UIInventory.InventoryScope.Bag:
			tooltipText = "[000000]Bag\nItems that take bag space[-]";
			break;
		case UIInventory.InventoryScope.Mine:
			tooltipText = "[000000]Character\nThis character's items, including its own [770078]Account Items[-][-]";
			break;
		case UIInventory.InventoryScope.AccountItems:
			tooltipText = "[770078]Account[-]\n[000000]Every [770078]Account Item[-], including duplicates[-]";
			break;
		default:
			tooltipText = "[000000]All\nThis character's items plus one of each [770078]Account Item[-]\nshared by your other characters[-]";
			break;
		}
		Tooltip.ShowAtMousePosition(tooltipText, UIWidget.Pivot.TopLeft, null);
	}

	// Token: 0x06003657 RID: 13911 RVA: 0x0017DD74 File Offset: 0x0017BF74
	public void OnSubCategoryClicked(int categoryIndex)
	{
		this.glow.transform.SetParent(this.subCategories[categoryIndex].ItemCategoryButton.Button.transform, false);
		this.glow.SetActive(true);
		this.mainGlow.SetActive(false);
		Action<UIInventory.FilterType, bool> action = this.onFilterClicked;
		if (action == null)
		{
			return;
		}
		action(this.subCategories[categoryIndex].ItemCategory, false);
	}

	// Token: 0x06003658 RID: 13912 RVA: 0x0017DDE8 File Offset: 0x0017BFE8
	public UIInventory.SortType Show(UIInventory.FilterType? subCategory, UIInventory.SortType sortType)
	{
		if (this.mainCategory.ItemCategory != UIInventory.FilterType.Equipped)
		{
			this.arrow.SetActive(true);
		}
		if (subCategory == null)
		{
			this.mainGlow.SetActive(true);
			using (List<UIInventoryCategory.ScopeEntry>.Enumerator enumerator = this.scopeButtons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					UIInventoryCategory.ScopeEntry scopeEntry = enumerator.Current;
					if (scopeEntry.Scope == UIInventory.CurrentScope)
					{
						this.glow.transform.SetParent(scopeEntry.Button.Button.transform, false);
						this.glow.SetActive(true);
					}
				}
				goto IL_111;
			}
		}
		this.mainGlow.SetActive(false);
		for (int i = 0; i < this.subCategories.Count; i++)
		{
			if (this.subCategories[i].ItemCategory == subCategory.Value)
			{
				this.glow.transform.SetParent(this.subCategories[i].ItemCategoryButton.Button.transform, false);
				this.glow.SetActive(true);
				break;
			}
		}
		IL_111:
		bool flag = false;
		foreach (UISortButton uisortButton in this.sortButtons)
		{
			for (int j = 0; j < uisortButton.entries.Count; j++)
			{
				if (uisortButton.entries[j].SortType == sortType)
				{
					uisortButton.SetButtonState(j + 1);
					flag = true;
					break;
				}
				uisortButton.SetButtonState(0);
			}
		}
		if (flag)
		{
			this.EnableSortButtons();
			this.FilterSortPanel.SetActive(true);
			return sortType;
		}
		this.DisableSortButtons();
		this.FilterSortPanel.SetActive(true);
		return UIInventory.SortType.MostRecentlyAdded;
	}

	// Token: 0x06003659 RID: 13913 RVA: 0x0017DFC8 File Offset: 0x0017C1C8
	private void EnableSortButtons()
	{
		if (this.isSortsShowing)
		{
			return;
		}
		this.isSortsShowing = true;
		this.SortMenuButtonHighlight.gameObject.SetActive(true);
		foreach (UISortButton uisortButton in this.sortButtons)
		{
			uisortButton.gameObject.SetActive(true);
		}
		this.SortGrid.Reposition();
		if (this.inventoryTabs.WindowBottomLeftCorner != null)
		{
			float num = this.inventoryTabs.WindowBottomLeftCorner.position.y - this.Bottom.worldCorners[1].y;
			if (num > 0f)
			{
				this.FilterSortPanel.transform.position = new Vector3(this.FilterSortPanel.transform.position.x, this.initialFilterSortPanelYPosition + num, this.FilterSortPanel.transform.position.z);
			}
		}
	}

	// Token: 0x0600365A RID: 13914 RVA: 0x0017E0DC File Offset: 0x0017C2DC
	private void DisableSortButtons()
	{
		if (!this.isSortsShowing)
		{
			return;
		}
		this.isSortsShowing = false;
		this.SortMenuButtonHighlight.gameObject.SetActive(false);
		foreach (UISortButton uisortButton in this.sortButtons)
		{
			uisortButton.SetButtonState(0);
			uisortButton.gameObject.SetActive(false);
		}
		this.SortGrid.Reposition();
		this.FilterSortPanel.transform.position = new Vector3(this.FilterSortPanel.transform.position.x, this.initialFilterSortPanelYPosition, this.FilterSortPanel.transform.position.z);
	}

	// Token: 0x0600365B RID: 13915 RVA: 0x0017E1AC File Offset: 0x0017C3AC
	private UIInventory.SortType SelectFirstSortButton()
	{
		UISortButton uisortButton = this.sortButtons.First<UISortButton>();
		uisortButton.SetButtonState(1);
		return uisortButton.entries[0].SortType;
	}

	// Token: 0x0600365C RID: 13916 RVA: 0x0017E1D0 File Offset: 0x0017C3D0
	private void onShowHideSortsClicked(GameObject go)
	{
		if (!this.isSortsShowing)
		{
			this.EnableSortButtons();
			Action<UIInventory.SortType> action = this.onSortClicked;
			if (action == null)
			{
				return;
			}
			action(this.SelectFirstSortButton());
			return;
		}
		else
		{
			this.DisableSortButtons();
			Action<UIInventory.SortType> action2 = this.onSortClicked;
			if (action2 == null)
			{
				return;
			}
			action2(UIInventory.SortType.MostRecentlyAdded);
			return;
		}
	}

	// Token: 0x0600365D RID: 13917 RVA: 0x0017E20E File Offset: 0x0017C40E
	public void Hide()
	{
		this.mainGlow.SetActive(false);
		this.FilterSortPanel.SetActive(false);
		this.arrow.SetActive(false);
	}

	// Token: 0x0600365E RID: 13918 RVA: 0x0017E234 File Offset: 0x0017C434
	private void OnResetAllSortButtons()
	{
		foreach (UISortButton uisortButton in this.sortButtons)
		{
			uisortButton.ResetButtonState();
		}
	}

	// Token: 0x0600365F RID: 13919 RVA: 0x0017E284 File Offset: 0x0017C484
	private void OnSortButtonClicked(UIInventory.SortType sortingType)
	{
		Action<UIInventory.SortType> action = this.onSortClicked;
		if (action == null)
		{
			return;
		}
		action(sortingType);
	}

	// Token: 0x06003660 RID: 13920 RVA: 0x0017E298 File Offset: 0x0017C498
	private void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.mainCategory.ItemCategoryButton.Button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnMainCategoryClicked));
		if (this.subscribedFuncs.Count > 0)
		{
			for (int i = 0; i < this.subCategories.Count; i++)
			{
				UIEventListener uieventListener2 = UIEventListener.Get(this.subCategories[i].ItemCategoryButton.Button.gameObject);
				uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, this.subscribedFuncs[i]);
			}
		}
		this.subscribedFuncs.Clear();
		foreach (UISortButton uisortButton in this.sortButtons)
		{
			uisortButton.onClick = (Action<UIInventory.SortType>)Delegate.Remove(uisortButton.onClick, new Action<UIInventory.SortType>(this.OnSortButtonClicked));
			uisortButton.onResetAll = (Action)Delegate.Remove(uisortButton.onResetAll, new Action(this.OnResetAllSortButtons));
		}
		int num = 0;
		while (num < this.scopeFuncs.Count && num < this.scopeButtons.Count)
		{
			if (!(this.scopeButtons[num].Button == null))
			{
				UIEventListener uieventListener3 = UIEventListener.Get(this.scopeButtons[num].Button.Button.gameObject);
				uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, this.scopeFuncs[num]);
				uieventListener3.onTooltip = (UIEventListener.BoolDelegate)Delegate.Remove(uieventListener3.onTooltip, this.scopeTooltipFuncs[num]);
			}
			num++;
		}
		this.scopeFuncs.Clear();
		this.scopeTooltipFuncs.Clear();
	}

	// Token: 0x04003438 RID: 13368
	public UIInventoryCategory.SubcategoryEntry mainCategory;

	// Token: 0x04003439 RID: 13369
	public List<UIInventoryCategory.SubcategoryEntry> subCategories;

	// Token: 0x0400343A RID: 13370
	public List<UIInventoryCategory.ScopeEntry> scopeButtons = new List<UIInventoryCategory.ScopeEntry>();

	// Token: 0x0400343B RID: 13371
	public List<UISortButton> sortButtons;

	// Token: 0x0400343C RID: 13372
	public UILabel label;

	// Token: 0x0400343D RID: 13373
	public GameObject mainGlow;

	// Token: 0x0400343E RID: 13374
	public GameObject glow;

	// Token: 0x0400343F RID: 13375
	public GameObject FilterSortPanel;

	// Token: 0x04003440 RID: 13376
	public GameObject arrow;

	// Token: 0x04003441 RID: 13377
	public Material grayOutMaterial;

	// Token: 0x04003442 RID: 13378
	public UIButton ShowHideSortsBtn;

	// Token: 0x04003443 RID: 13379
	public UIGrid SortGrid;

	// Token: 0x04003444 RID: 13380
	public UIGrid SubCategoryGrid;

	// Token: 0x04003445 RID: 13381
	public UISprite SortMenuButtonHighlight;

	// Token: 0x04003446 RID: 13382
	public UIWidget Top;

	// Token: 0x04003447 RID: 13383
	public UIWidget Bottom;

	// Token: 0x04003448 RID: 13384
	public Action<UIInventory.FilterType, bool> onFilterClicked;

	// Token: 0x04003449 RID: 13385
	public Action<UIInventory.SortType> onSortClicked;

	// Token: 0x0400344A RID: 13386
	public Action<UIInventory.InventoryScope> onScopeClicked;

	// Token: 0x0400344B RID: 13387
	private float initialFilterSortPanelYPosition;

	// Token: 0x0400344C RID: 13388
	private UIInventoryTabs inventoryTabs;

	// Token: 0x0400344D RID: 13389
	private bool initialized;

	// Token: 0x0400344E RID: 13390
	private bool isSortsShowing;

	// Token: 0x0400344F RID: 13391
	private List<UIEventListener.VoidDelegate> subscribedFuncs = new List<UIEventListener.VoidDelegate>();

	// Token: 0x04003450 RID: 13392
	private List<UIEventListener.VoidDelegate> scopeFuncs = new List<UIEventListener.VoidDelegate>();

	// Token: 0x04003451 RID: 13393
	private List<UIEventListener.BoolDelegate> scopeTooltipFuncs = new List<UIEventListener.BoolDelegate>();

	// Token: 0x04003452 RID: 13394
	private Texture mainTextureDefault;

	// Token: 0x04003453 RID: 13395
	private string mainLabelDefault;

	// Token: 0x04003454 RID: 13396
	private bool isSortButtonsEnabled;

	// Token: 0x02000DFE RID: 3582
	[Serializable]
	public class SubcategoryEntry
	{
		// Token: 0x0400532E RID: 21294
		public UIInventory.FilterType ItemCategory;

		// Token: 0x0400532F RID: 21295
		public UIInventoryCategoryButton ItemCategoryButton;
	}

	// Token: 0x02000DFF RID: 3583
	[Serializable]
	public class ScopeEntry
	{
		// Token: 0x04005330 RID: 21296
		public UIInventory.InventoryScope Scope;

		// Token: 0x04005331 RID: 21297
		public UIInventoryCategoryButton Button;
	}
}
