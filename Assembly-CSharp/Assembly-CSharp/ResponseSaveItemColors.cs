using System;

// Token: 0x0200055B RID: 1371
public class ResponseSaveItemColors : Response
{
	// Token: 0x06002228 RID: 8744 RVA: 0x000CBE11 File Offset: 0x000CA011
	public ResponseSaveItemColors()
	{
		this.type = 46;
		this.cmd = 66;
	}

	// Token: 0x04001F5A RID: 8026
	public bool Success;

	// Token: 0x04001F5B RID: 8027
	public int ItemID;

	// Token: 0x04001F5C RID: 8028
	public int NewItemID;

	// Token: 0x04001F5D RID: 8029
	public string Message;

	// Token: 0x04001F5E RID: 8030
	public string Name;
}
