using System;

// Token: 0x0200042B RID: 1067
public class RequestDisconnect : Request
{
	// Token: 0x0600209F RID: 8351 RVA: 0x000C92CE File Offset: 0x000C74CE
	public RequestDisconnect()
	{
		this.type = 30;
		this.cmd = Com.CmdNone;
	}
}
