using System;

// Token: 0x020004E9 RID: 1257
public class ResponseFriend : Response, IMessage
{
	// Token: 0x0600218E RID: 8590 RVA: 0x000CAF86 File Offset: 0x000C9186
	public ResponseFriend()
	{
		this.type = 29;
		this.cmd = 1;
	}

	// Token: 0x0600218F RID: 8591 RVA: 0x000CAF9D File Offset: 0x000C919D
	public int GetID()
	{
		return this.FriendID;
	}

	// Token: 0x06002190 RID: 8592 RVA: 0x000CAFA5 File Offset: 0x000C91A5
	public string GetName()
	{
		return this.From;
	}

	// Token: 0x06002191 RID: 8593 RVA: 0x000CAFAD File Offset: 0x000C91AD
	public string GetMessage()
	{
		return "Add friend?";
	}

	// Token: 0x04001DF3 RID: 7667
	public int CharID;

	// Token: 0x04001DF4 RID: 7668
	public int FriendID;

	// Token: 0x04001DF5 RID: 7669
	public string From;
}
