using System;

// Token: 0x0200047A RID: 1146
public class RequestPvPToggle : Request
{
	// Token: 0x06002109 RID: 8457 RVA: 0x000C9E51 File Offset: 0x000C8051
	public RequestPvPToggle(bool isPvPFlagged)
	{
		this.type = 20;
		this.cmd = 1;
		this.isPvPFlagged = isPvPFlagged;
	}

	// Token: 0x04001BC6 RID: 7110
	public bool isPvPFlagged;
}
