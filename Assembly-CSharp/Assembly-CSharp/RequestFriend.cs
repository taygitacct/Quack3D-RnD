using System;

// Token: 0x02000439 RID: 1081
public class RequestFriend : Request
{
	// Token: 0x060020B5 RID: 8373 RVA: 0x000C9520 File Offset: 0x000C7720
	public RequestFriend()
	{
		this.type = 29;
		this.cmd = 1;
	}

	// Token: 0x04001B5E RID: 7006
	public int CharID;

	// Token: 0x04001B5F RID: 7007
	public int FriendID;

	// Token: 0x04001B60 RID: 7008
	public string Name = "";
}
