using System;

// Token: 0x020004E5 RID: 1253
public class ResponseFishingBobberSpawn : Response
{
	// Token: 0x06002186 RID: 8582 RVA: 0x000CAE8F File Offset: 0x000C908F
	public ResponseFishingBobberSpawn()
	{
		this.type = 39;
		this.cmd = 2;
	}

	// Token: 0x06002187 RID: 8583 RVA: 0x000CAEA6 File Offset: 0x000C90A6
	public ResponseFishingBobberSpawn(int playerID, int machineID)
	{
		this.type = 39;
		this.cmd = 2;
		this.playerID = playerID;
		this.machineID = machineID;
	}

	// Token: 0x04001DEA RID: 7658
	public int playerID;

	// Token: 0x04001DEB RID: 7659
	public int machineID;
}
