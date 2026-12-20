using System;

// Token: 0x0200046C RID: 1132
public class RequestOpenInAdmin : Request
{
	// Token: 0x060020F8 RID: 8440 RVA: 0x000C9C77 File Offset: 0x000C7E77
	public RequestOpenInAdmin(int NpcID)
	{
		this.type = 46;
		this.cmd = 20;
		this.NpcID = NpcID;
	}

	// Token: 0x04001BB6 RID: 7094
	public int NpcID;
}
