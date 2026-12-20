using System;

// Token: 0x0200044F RID: 1103
public class RequestJoinQueue : Request
{
	// Token: 0x060020CF RID: 8399 RVA: 0x000C97FA File Offset: 0x000C79FA
	public RequestJoinQueue(int queueID, string password = "", bool createPrivate = false)
	{
		this.type = 36;
		this.cmd = 4;
		this.queueID = queueID;
		this.password = password;
		this.createPrivate = createPrivate;
	}

	// Token: 0x04001B87 RID: 7047
	public int queueID;

	// Token: 0x04001B88 RID: 7048
	public string password;

	// Token: 0x04001B89 RID: 7049
	public bool createPrivate;
}
