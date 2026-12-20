using System;

// Token: 0x0200043C RID: 1084
public class RequestFriendList : Request
{
	// Token: 0x060020B8 RID: 8376 RVA: 0x000C9570 File Offset: 0x000C7770
	public RequestFriendList()
	{
		this.type = 29;
		this.cmd = 4;
	}

	// Token: 0x04001B65 RID: 7013
	public int CharID;
}
