using System;
using System.Collections.Generic;

// Token: 0x0200047F RID: 1151
public class RequestQuestLoad : Request
{
	// Token: 0x0600210E RID: 8462 RVA: 0x000C9ED7 File Offset: 0x000C80D7
	public RequestQuestLoad()
	{
		this.type = 15;
		this.cmd = 1;
	}

	// Token: 0x04001BCC RID: 7116
	public List<int> QuestIDs;
}
