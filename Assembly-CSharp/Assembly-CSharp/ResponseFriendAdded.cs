using System;

// Token: 0x020004EB RID: 1259
public class ResponseFriendAdded : Response, IMessage
{
	// Token: 0x06002194 RID: 8596 RVA: 0x000CAFE9 File Offset: 0x000C91E9
	public ResponseFriendAdded()
	{
		this.type = 29;
		this.cmd = 1;
	}

	// Token: 0x06002195 RID: 8597 RVA: 0x000CB000 File Offset: 0x000C9200
	public int GetID()
	{
		return -1;
	}

	// Token: 0x06002196 RID: 8598 RVA: 0x000CB003 File Offset: 0x000C9203
	public string GetName()
	{
		return this.Name;
	}

	// Token: 0x06002197 RID: 8599 RVA: 0x000CB00B File Offset: 0x000C920B
	public string GetMessage()
	{
		return "You are now friends with " + this.Name;
	}

	// Token: 0x04001DF9 RID: 7673
	public string Name;
}
