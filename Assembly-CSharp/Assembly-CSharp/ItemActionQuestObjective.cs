using System;

// Token: 0x0200030F RID: 783
public class ItemActionQuestObjective : ItemAction
{
	// Token: 0x060019EC RID: 6636 RVA: 0x000A4D2A File Offset: 0x000A2F2A
	public ItemActionQuestObjective(int questid, int qoid) : base(ItemActionType.QuestObjective)
	{
		this.QuestID = questid;
		this.QOID = qoid;
	}

	// Token: 0x0400136C RID: 4972
	public int QuestID;

	// Token: 0x0400136D RID: 4973
	public int QOID;
}
