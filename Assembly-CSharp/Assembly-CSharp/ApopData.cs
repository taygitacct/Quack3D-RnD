using System;
using System.Collections.Generic;

// Token: 0x020001B4 RID: 436
public class ApopData
{
	// Token: 0x06000741 RID: 1857 RVA: 0x00023566 File Offset: 0x00021766
	public void SafeAddChildren(int id)
	{
		if (!this.ChildrenIDs.Contains(id))
		{
			this.ChildrenIDs.Add(id);
		}
	}

	// Token: 0x0400060F RID: 1551
	public int ID;

	// Token: 0x04000610 RID: 1552
	public int ParentID;

	// Token: 0x04000611 RID: 1553
	public int Type;

	// Token: 0x04000612 RID: 1554
	public int SortingOrder;

	// Token: 0x04000613 RID: 1555
	public string Icon;

	// Token: 0x04000614 RID: 1556
	public string Label;

	// Token: 0x04000615 RID: 1557
	public bool IsAutoTrigger;

	// Token: 0x04000616 RID: 1558
	public string Action;

	// Token: 0x04000617 RID: 1559
	public string Requirements;

	// Token: 0x04000618 RID: 1560
	public string NpcName;

	// Token: 0x04000619 RID: 1561
	public string NpcTitle;

	// Token: 0x0400061A RID: 1562
	public string ImageUrl;

	// Token: 0x0400061B RID: 1563
	public bool DontHideWhenLocked;

	// Token: 0x0400061C RID: 1564
	public string RequirementsText;

	// Token: 0x0400061D RID: 1565
	public int sagaID;

	// Token: 0x0400061E RID: 1566
	public string ImageTitle;

	// Token: 0x0400061F RID: 1567
	public string ImageDescription;

	// Token: 0x04000620 RID: 1568
	public bool bStaff;

	// Token: 0x04000621 RID: 1569
	public DateTime DateStart;

	// Token: 0x04000622 RID: 1570
	public DateTime DateEnd;

	// Token: 0x04000623 RID: 1571
	public string StrMeta;

	// Token: 0x04000624 RID: 1572
	public List<int> ChildrenIDs = new List<int>();
}
