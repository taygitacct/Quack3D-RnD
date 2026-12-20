using System;

// Token: 0x02000560 RID: 1376
internal class ResponseServerDisconnect : Response
{
	// Token: 0x0600222D RID: 8749 RVA: 0x000CBEB0 File Offset: 0x000CA0B0
	public ResponseServerDisconnect(string msg)
	{
		this.type = 17;
		this.cmd = 23;
		this.message = msg;
	}

	// Token: 0x04001F6A RID: 8042
	public string message;
}
