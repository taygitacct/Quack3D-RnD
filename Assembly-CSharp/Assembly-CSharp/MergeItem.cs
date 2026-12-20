using System;

// Token: 0x0200031D RID: 797
public class MergeItem : Item
{
	// Token: 0x06001A5B RID: 6747 RVA: 0x000A7722 File Offset: 0x000A5922
	public MergeItem()
	{
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x000A772A File Offset: 0x000A592A
	public MergeItem(Item item, int mid, int iid, int qty, int sortorder) : base(item, qty)
	{
		this.MergeID = mid;
		this.ItemID = iid;
		this.Qty = qty;
		this.SortOrder = sortorder;
	}

	// Token: 0x040013D7 RID: 5079
	public int MergeID;

	// Token: 0x040013D8 RID: 5080
	public int ItemID;

	// Token: 0x040013D9 RID: 5081
	public int SortOrder;
}
