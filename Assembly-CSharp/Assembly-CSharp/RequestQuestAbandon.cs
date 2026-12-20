using System;

// Token: 0x0200047C RID: 1148
public class RequestQuestAbandon : Request
{
	// Token: 0x0600210B RID: 8459 RVA: 0x000C9E87 File Offset: 0x000C8087
	public RequestQuestAbandon()
	{
		this.type = 15;
		this.cmd = 3;
	}

	// Token: 0x04001BC7 RID: 7111
	public int QuestID;
}
