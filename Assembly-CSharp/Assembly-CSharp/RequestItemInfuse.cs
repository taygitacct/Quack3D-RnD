using System;

// Token: 0x02000250 RID: 592
public class RequestItemInfuse : Request
{
	// Token: 0x06000FFC RID: 4092 RVA: 0x0005DBA6 File Offset: 0x0005BDA6
	public RequestItemInfuse()
	{
		this.type = 10;
		this.cmd = 13;
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x0005DBBE File Offset: 0x0005BDBE
	public RequestItemInfuse(long charItemID)
	{
		this.type = 10;
		this.cmd = 13;
		this.CharItemID = charItemID;
	}

	// Token: 0x04000BCB RID: 3019
	public long CharItemID;
}
