using System;
using System.Collections.Generic;

// Token: 0x020004C7 RID: 1223
public class ResponseDataSync : Response
{
	// Token: 0x04001D59 RID: 7513
	public int status;

	// Token: 0x04001D5A RID: 7514
	public int UserID;

	// Token: 0x04001D5B RID: 7515
	public int ID;

	// Token: 0x04001D5C RID: 7516
	public byte Level;

	// Token: 0x04001D5D RID: 7517
	public int XP;

	// Token: 0x04001D5E RID: 7518
	public int XPToLevel;

	// Token: 0x04001D5F RID: 7519
	public int ExpectedStat;

	// Token: 0x04001D60 RID: 7520
	public int Gold;

	// Token: 0x04001D61 RID: 7521
	public int MC;

	// Token: 0x04001D62 RID: 7522
	public Dictionary<int, List<InventoryItem>> items;

	// Token: 0x04001D63 RID: 7523
	public List<Merge> merges;

	// Token: 0x04001D64 RID: 7524
	public List<CharClass> charClasses;

	// Token: 0x04001D65 RID: 7525
	public Dictionary<int, bool> Quests;

	// Token: 0x04001D66 RID: 7526
	public Dictionary<int, int> QuestObjectives;

	// Token: 0x04001D67 RID: 7527
	public string QuestString;

	// Token: 0x04001D68 RID: 7528
	public Dictionary<string, long> BitFields;

	// Token: 0x04001D69 RID: 7529
	public float TS;

	// Token: 0x04001D6A RID: 7530
	public DateTime ServerTime;

	// Token: 0x04001D6B RID: 7531
	public int BankVault;

	// Token: 0x04001D6C RID: 7532
	public float XPMultiplier;

	// Token: 0x04001D6D RID: 7533
	public float GoldMultiplier;

	// Token: 0x04001D6E RID: 7534
	public float CXPMultiplier;

	// Token: 0x04001D6F RID: 7535
	public float DailyQuestMultiplier;

	// Token: 0x04001D70 RID: 7536
	public float DailyTaskMultiplier;
}
