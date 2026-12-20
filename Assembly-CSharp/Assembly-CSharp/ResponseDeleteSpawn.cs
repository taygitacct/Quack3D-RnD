using System;

// Token: 0x020004CE RID: 1230
public class ResponseDeleteSpawn : Response
{
	// Token: 0x06002167 RID: 8551 RVA: 0x000CAAAE File Offset: 0x000C8CAE
	public ResponseDeleteSpawn(int SpawnID)
	{
		this.type = 46;
		this.cmd = 14;
		this.SpawnID = SpawnID;
	}

	// Token: 0x04001D80 RID: 7552
	public int SpawnID;
}
