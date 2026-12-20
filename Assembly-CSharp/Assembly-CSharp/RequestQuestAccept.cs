using System;

// Token: 0x0200047D RID: 1149
public class RequestQuestAccept : Request
{
	// Token: 0x0600210C RID: 8460 RVA: 0x000C9E9E File Offset: 0x000C809E
	public RequestQuestAccept()
	{
		this.type = 15;
		this.cmd = 2;
	}

	// Token: 0x04001BC8 RID: 7112
	public int QuestID;
}
