using System;

// Token: 0x02000468 RID: 1128
public class RequestNPCDialogueEnd : Request
{
	// Token: 0x060020F2 RID: 8434 RVA: 0x000C9BCA File Offset: 0x000C7DCA
	public RequestNPCDialogueEnd()
	{
		this.type = 18;
		this.cmd = 4;
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x000C9BE1 File Offset: 0x000C7DE1
	public RequestNPCDialogueEnd(int spawnID)
	{
		this.type = 18;
		this.cmd = 4;
		this.spawnID = spawnID;
	}

	// Token: 0x04001BB2 RID: 7090
	public int spawnID;
}
