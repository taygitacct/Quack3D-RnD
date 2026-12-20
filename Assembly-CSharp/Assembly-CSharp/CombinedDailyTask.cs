using System;

// Token: 0x020002E7 RID: 743
public class CombinedDailyTask
{
	// Token: 0x170002BA RID: 698
	// (get) Token: 0x0600166B RID: 5739 RVA: 0x0008C0DD File Offset: 0x0008A2DD
	// (set) Token: 0x0600166C RID: 5740 RVA: 0x0008C0E5 File Offset: 0x0008A2E5
	public int taskID { get; set; }

	// Token: 0x170002BB RID: 699
	// (get) Token: 0x0600166D RID: 5741 RVA: 0x0008C0EE File Offset: 0x0008A2EE
	// (set) Token: 0x0600166E RID: 5742 RVA: 0x0008C0F6 File Offset: 0x0008A2F6
	public int curQty { get; set; }

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x0600166F RID: 5743 RVA: 0x0008C0FF File Offset: 0x0008A2FF
	// (set) Token: 0x06001670 RID: 5744 RVA: 0x0008C107 File Offset: 0x0008A307
	public bool collected { get; set; }

	// Token: 0x170002BD RID: 701
	// (get) Token: 0x06001671 RID: 5745 RVA: 0x0008C110 File Offset: 0x0008A310
	// (set) Token: 0x06001672 RID: 5746 RVA: 0x0008C118 File Offset: 0x0008A318
	public string name { get; set; }

	// Token: 0x170002BE RID: 702
	// (get) Token: 0x06001673 RID: 5747 RVA: 0x0008C121 File Offset: 0x0008A321
	// (set) Token: 0x06001674 RID: 5748 RVA: 0x0008C129 File Offset: 0x0008A329
	public string desc { get; set; }

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x06001675 RID: 5749 RVA: 0x0008C132 File Offset: 0x0008A332
	// (set) Token: 0x06001676 RID: 5750 RVA: 0x0008C13A File Offset: 0x0008A33A
	public int targetQty { get; set; }

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x06001677 RID: 5751 RVA: 0x0008C143 File Offset: 0x0008A343
	// (set) Token: 0x06001678 RID: 5752 RVA: 0x0008C14B File Offset: 0x0008A34B
	public int xpReward { get; set; }

	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06001679 RID: 5753 RVA: 0x0008C154 File Offset: 0x0008A354
	// (set) Token: 0x0600167A RID: 5754 RVA: 0x0008C15C File Offset: 0x0008A35C
	public int goldReward { get; set; }

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x0600167B RID: 5755 RVA: 0x0008C165 File Offset: 0x0008A365
	// (set) Token: 0x0600167C RID: 5756 RVA: 0x0008C16D File Offset: 0x0008A36D
	public bool completed { get; set; }

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x0600167D RID: 5757 RVA: 0x0008C176 File Offset: 0x0008A376
	// (set) Token: 0x0600167E RID: 5758 RVA: 0x0008C17E File Offset: 0x0008A37E
	public float completionPercent { get; set; }

	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x0600167F RID: 5759 RVA: 0x0008C187 File Offset: 0x0008A387
	// (set) Token: 0x06001680 RID: 5760 RVA: 0x0008C18F File Offset: 0x0008A38F
	public bool visible { get; set; }

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x06001681 RID: 5761 RVA: 0x0008C198 File Offset: 0x0008A398
	// (set) Token: 0x06001682 RID: 5762 RVA: 0x0008C1A0 File Offset: 0x0008A3A0
	public int category { get; set; }

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06001683 RID: 5763 RVA: 0x0008C1A9 File Offset: 0x0008A3A9
	// (set) Token: 0x06001684 RID: 5764 RVA: 0x0008C1B1 File Offset: 0x0008A3B1
	public bool metaTask { get; set; }

	// Token: 0x06001685 RID: 5765 RVA: 0x0008C1BC File Offset: 0x0008A3BC
	public CombinedDailyTask(int ID, int cur, int target, string description, int xp, int gold, bool collect, bool vis, int cat, bool meta)
	{
		this.taskID = ID;
		this.curQty = cur;
		this.targetQty = target;
		this.desc = description;
		this.xpReward = xp;
		this.goldReward = gold;
		this.collected = collect;
		this.visible = vis;
		this.category = cat;
		this.metaTask = meta;
		this.completionPercent = (float)this.curQty / (float)this.targetQty;
		if (this.curQty >= this.targetQty)
		{
			this.completed = true;
			if (this.collected)
			{
				this.completionPercent = 0f;
				return;
			}
		}
		else
		{
			this.completed = false;
		}
	}
}
