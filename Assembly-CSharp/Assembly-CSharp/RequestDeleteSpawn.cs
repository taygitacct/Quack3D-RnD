using System;

// Token: 0x02000429 RID: 1065
public class RequestDeleteSpawn : Request
{
	// Token: 0x0600209D RID: 8349 RVA: 0x000C9259 File Offset: 0x000C7459
	public RequestDeleteSpawn(int SpawnID)
	{
		this.type = 46;
		this.cmd = 5;
		this.SpawnID = SpawnID;
	}

	// Token: 0x04001B2C RID: 6956
	public int SpawnID;
}
