using System;

// Token: 0x02000410 RID: 1040
public class RequestAddSpawn : Request
{
	// Token: 0x0600207E RID: 8318 RVA: 0x000C8E49 File Offset: 0x000C7049
	public RequestAddSpawn()
	{
		this.type = 46;
		this.cmd = 4;
	}

	// Token: 0x0600207F RID: 8319 RVA: 0x000C8E60 File Offset: 0x000C7060
	public RequestAddSpawn(int SpawnListNpcID, int SpawnID, int NpcID)
	{
		this.type = 46;
		this.cmd = 4;
		this.SpawnListNpcID = SpawnListNpcID;
		this.SpawnID = SpawnID;
		this.NpcID = NpcID;
	}

	// Token: 0x04001AE5 RID: 6885
	public int SpawnListNpcID;

	// Token: 0x04001AE6 RID: 6886
	public int SpawnID;

	// Token: 0x04001AE7 RID: 6887
	public int NpcID;
}
