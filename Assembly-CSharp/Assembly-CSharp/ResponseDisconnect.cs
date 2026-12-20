using System;

// Token: 0x020004A1 RID: 1185
public class ResponseDisconnect : Response
{
	// Token: 0x06002133 RID: 8499 RVA: 0x000CA447 File Offset: 0x000C8647
	public ResponseDisconnect()
	{
		this.type = 30;
		this.cmd = Com.CmdNone;
	}
}
