using System;

// Token: 0x0200043B RID: 1083
public class RequestFriendDelete : Request
{
	// Token: 0x060020B7 RID: 8375 RVA: 0x000C9559 File Offset: 0x000C7759
	public RequestFriendDelete()
	{
		this.type = 29;
		this.cmd = 3;
	}

	// Token: 0x04001B63 RID: 7011
	public int CharID;

	// Token: 0x04001B64 RID: 7012
	public int FriendID;
}
