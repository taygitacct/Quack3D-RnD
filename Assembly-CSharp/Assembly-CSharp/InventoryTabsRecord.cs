using System;

// Token: 0x020005E3 RID: 1507
public class InventoryTabsRecord
{
	// Token: 0x1700045F RID: 1119
	// (get) Token: 0x060025A2 RID: 9634 RVA: 0x000DC7F7 File Offset: 0x000DA9F7
	// (set) Token: 0x060025A3 RID: 9635 RVA: 0x000DC7FF File Offset: 0x000DA9FF
	public UIInventory.FilterType MainCategory { get; private set; }

	// Token: 0x17000460 RID: 1120
	// (get) Token: 0x060025A4 RID: 9636 RVA: 0x000DC808 File Offset: 0x000DAA08
	// (set) Token: 0x060025A5 RID: 9637 RVA: 0x000DC810 File Offset: 0x000DAA10
	public UIInventory.FilterType SubCategory { get; private set; }

	// Token: 0x17000461 RID: 1121
	// (get) Token: 0x060025A6 RID: 9638 RVA: 0x000DC819 File Offset: 0x000DAA19
	// (set) Token: 0x060025A7 RID: 9639 RVA: 0x000DC821 File Offset: 0x000DAA21
	public UIInventory.SortType SortType { get; private set; }

	// Token: 0x17000462 RID: 1122
	// (get) Token: 0x060025A8 RID: 9640 RVA: 0x000DC82A File Offset: 0x000DAA2A
	// (set) Token: 0x060025A9 RID: 9641 RVA: 0x000DC832 File Offset: 0x000DAA32
	public bool IsMainCategory { get; private set; }

	// Token: 0x060025AA RID: 9642 RVA: 0x000DC83B File Offset: 0x000DAA3B
	public InventoryTabsRecord(UIInventory.FilterType mainCategory, UIInventory.FilterType? subCategory, UIInventory.SortType sortType)
	{
		this.Update(mainCategory, subCategory, sortType);
	}

	// Token: 0x060025AB RID: 9643 RVA: 0x000DC84C File Offset: 0x000DAA4C
	public void Update(UIInventory.FilterType mainCategory, UIInventory.FilterType? subCategory, UIInventory.SortType sortType)
	{
		this.MainCategory = mainCategory;
		this.SortType = sortType;
		if (subCategory != null)
		{
			this.SubCategory = subCategory.Value;
			this.IsMainCategory = false;
			return;
		}
		this.MainCategory = mainCategory;
		this.IsMainCategory = true;
	}
}
