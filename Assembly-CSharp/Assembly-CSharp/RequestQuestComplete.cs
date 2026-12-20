using System;
using System.Collections.Generic;

// Token: 0x0200047E RID: 1150
public class RequestQuestComplete : Request
{
	// Token: 0x0600210D RID: 8461 RVA: 0x000C9EB5 File Offset: 0x000C80B5
	public RequestQuestComplete()
	{
		this.type = 15;
		this.cmd = 4;
	}

	// Token: 0x04001BC9 RID: 7113
	public int QuestID;

	// Token: 0x04001BCA RID: 7114
	public int ChosenRewardID;

	// Token: 0x04001BCB RID: 7115
	public Queue<int> ChosenRewardIDs = new Queue<int>();
}
