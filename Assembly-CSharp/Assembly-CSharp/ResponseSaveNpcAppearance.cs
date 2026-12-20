using System;

// Token: 0x02000490 RID: 1168
public class ResponseSaveNpcAppearance : Response
{
	// Token: 0x0600211F RID: 8479 RVA: 0x000CA0C9 File Offset: 0x000C82C9
	public ResponseSaveNpcAppearance()
	{
		this.type = 46;
		this.cmd = 74;
	}

	// Token: 0x04001C95 RID: 7317
	public bool Success;

	// Token: 0x04001C96 RID: 7318
	public int NpcID;

	// Token: 0x04001C97 RID: 7319
	public string Message;
}
