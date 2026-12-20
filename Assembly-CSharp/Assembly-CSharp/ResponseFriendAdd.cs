using System;

// Token: 0x020004EA RID: 1258
public class ResponseFriendAdd : Response
{
	// Token: 0x06002192 RID: 8594 RVA: 0x000CAFB4 File Offset: 0x000C91B4
	public ResponseFriendAdd()
	{
		this.type = 29;
		this.cmd = 2;
	}

	// Token: 0x06002193 RID: 8595 RVA: 0x000CAFCB File Offset: 0x000C91CB
	public ResponseFriendAdd(FriendData f)
	{
		this.type = 29;
		this.cmd = 2;
		this.friend = f;
	}

	// Token: 0x04001DF6 RID: 7670
	public int CharID;

	// Token: 0x04001DF7 RID: 7671
	public int FriendID;

	// Token: 0x04001DF8 RID: 7672
	public FriendData friend;
}
