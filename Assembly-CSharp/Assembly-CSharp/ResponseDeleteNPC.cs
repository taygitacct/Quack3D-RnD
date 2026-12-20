using System;

// Token: 0x020004CC RID: 1228
public class ResponseDeleteNPC : Response
{
	// Token: 0x06002165 RID: 8549 RVA: 0x000CAA62 File Offset: 0x000C8C62
	public ResponseDeleteNPC(int SpawnListNpcID, int SpawnID)
	{
		this.type = 46;
		this.cmd = 16;
		this.SpawnListNpcID = SpawnListNpcID;
		this.SpawnID = SpawnID;
	}

	// Token: 0x04001D7C RID: 7548
	public int SpawnListNpcID;

	// Token: 0x04001D7D RID: 7549
	public int SpawnID;
}
