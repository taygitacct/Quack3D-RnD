using System;

// Token: 0x0200043A RID: 1082
public class RequestFriendAdd : Request
{
	// Token: 0x060020B6 RID: 8374 RVA: 0x000C9542 File Offset: 0x000C7742
	public RequestFriendAdd()
	{
		this.type = 29;
		this.cmd = 2;
	}

	// Token: 0x04001B61 RID: 7009
	public int FriendID;

	// Token: 0x04001B62 RID: 7010
	public bool Confirm;
}
