using System;

// Token: 0x02000475 RID: 1141
internal class RequestPing : Request
{
	// Token: 0x06002104 RID: 8452 RVA: 0x000C9DBB File Offset: 0x000C7FBB
	public RequestPing(int ID)
	{
		this.type = 37;
		this.cmd = 1;
		this.ID = ID;
	}

	// Token: 0x04001BC1 RID: 7105
	public int ID;
}
