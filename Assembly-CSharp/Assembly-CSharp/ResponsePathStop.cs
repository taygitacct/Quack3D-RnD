using System;

// Token: 0x0200053D RID: 1341
public class ResponsePathStop : Response
{
	// Token: 0x06002201 RID: 8705 RVA: 0x000CBAAD File Offset: 0x000C9CAD
	public ResponsePathStop()
	{
	}

	// Token: 0x06002202 RID: 8706 RVA: 0x000CBAB5 File Offset: 0x000C9CB5
	public ResponsePathStop(int id)
	{
		this.type = 2;
		this.cmd = 3;
		this.ID = id;
	}

	// Token: 0x04001F0F RID: 7951
	public int ID;
}
