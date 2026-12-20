using System;

// Token: 0x0200024F RID: 591
public class RequestItemExtract : Request
{
	// Token: 0x06000FFA RID: 4090 RVA: 0x0005DB6F File Offset: 0x0005BD6F
	public RequestItemExtract()
	{
		this.type = 10;
		this.cmd = 14;
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x0005DB87 File Offset: 0x0005BD87
	public RequestItemExtract(long charItemID)
	{
		this.type = 10;
		this.cmd = 14;
		this.CharItemID = charItemID;
	}

	// Token: 0x04000BCA RID: 3018
	public long CharItemID;
}
