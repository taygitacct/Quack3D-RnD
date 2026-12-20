using System;

// Token: 0x020004E4 RID: 1252
public class ResponseFishingBobberDespawn : Response
{
	// Token: 0x06002184 RID: 8580 RVA: 0x000CAE53 File Offset: 0x000C9053
	public ResponseFishingBobberDespawn()
	{
		this.type = 39;
		this.cmd = 1;
	}

	// Token: 0x06002185 RID: 8581 RVA: 0x000CAE6A File Offset: 0x000C906A
	public ResponseFishingBobberDespawn(int playerID, int machineID)
	{
		this.type = 39;
		this.cmd = 1;
		this.playerID = playerID;
		this.machineID = machineID;
	}

	// Token: 0x04001DE8 RID: 7656
	public int playerID;

	// Token: 0x04001DE9 RID: 7657
	public int machineID;
}
