using System;

// Token: 0x020004D0 RID: 1232
public class ResponseDuplicateSpawn : Response
{
	// Token: 0x06002169 RID: 8553 RVA: 0x000CAAFA File Offset: 0x000C8CFA
	public ResponseDuplicateSpawn(int SrcSpawnID, int NewSpawnID)
	{
		this.type = 46;
		this.cmd = 62;
		this.SrcSpawnID = SrcSpawnID;
		this.NewSpawnID = NewSpawnID;
	}

	// Token: 0x04001D84 RID: 7556
	public int SrcSpawnID;

	// Token: 0x04001D85 RID: 7557
	public int NewSpawnID;
}
