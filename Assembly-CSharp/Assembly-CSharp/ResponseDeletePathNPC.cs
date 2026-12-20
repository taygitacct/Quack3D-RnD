using System;

// Token: 0x020004CD RID: 1229
public class ResponseDeletePathNPC : Response
{
	// Token: 0x06002166 RID: 8550 RVA: 0x000CAA88 File Offset: 0x000C8C88
	public ResponseDeletePathNPC(int SpawnID, int PathID)
	{
		this.type = 46;
		this.cmd = 19;
		this.SpawnID = SpawnID;
		this.PathID = PathID;
	}

	// Token: 0x04001D7E RID: 7550
	public int SpawnID;

	// Token: 0x04001D7F RID: 7551
	public int PathID;
}
