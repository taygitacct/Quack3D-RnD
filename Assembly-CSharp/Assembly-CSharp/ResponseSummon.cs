using System;

// Token: 0x0200056A RID: 1386
public class ResponseSummon : Response, IMessage
{
	// Token: 0x06002238 RID: 8760 RVA: 0x000CBF80 File Offset: 0x000CA180
	public ResponseSummon()
	{
		this.type = 29;
		this.cmd = 5;
	}

	// Token: 0x06002239 RID: 8761 RVA: 0x000CBF97 File Offset: 0x000CA197
	public int GetID()
	{
		return this.CharID;
	}

	// Token: 0x0600223A RID: 8762 RVA: 0x000CBF9F File Offset: 0x000CA19F
	public string GetName()
	{
		return this.From;
	}

	// Token: 0x0600223B RID: 8763 RVA: 0x000CBFA7 File Offset: 0x000CA1A7
	public string GetMessage()
	{
		return "invited you to play.";
	}

	// Token: 0x04001F83 RID: 8067
	public int CharID;

	// Token: 0x04001F84 RID: 8068
	public int FriendID;

	// Token: 0x04001F85 RID: 8069
	public string From;
}
