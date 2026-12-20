using System;

// Token: 0x02000576 RID: 1398
public class ResponseValidateDoc : Response
{
	// Token: 0x06002249 RID: 8777 RVA: 0x000CC155 File Offset: 0x000CA355
	public ResponseValidateDoc()
	{
		this.type = 46;
		this.cmd = 80;
	}

	// Token: 0x04001F9E RID: 8094
	public bool Ok;

	// Token: 0x04001F9F RID: 8095
	public string Message;

	// Token: 0x04001FA0 RID: 8096
	public string Kind;

	// Token: 0x04001FA1 RID: 8097
	public int ID;
}
