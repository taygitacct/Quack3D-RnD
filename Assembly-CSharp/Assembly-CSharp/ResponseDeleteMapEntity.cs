using System;

// Token: 0x020004CB RID: 1227
public class ResponseDeleteMapEntity : Response
{
	// Token: 0x06002164 RID: 8548 RVA: 0x000CAA43 File Offset: 0x000C8C43
	public ResponseDeleteMapEntity(int ID)
	{
		this.type = 46;
		this.cmd = 28;
		this.ID = ID;
	}

	// Token: 0x04001D7B RID: 7547
	public int ID;
}
