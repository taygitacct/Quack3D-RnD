using System;

// Token: 0x020004E6 RID: 1254
public class ResponseFishingFishCatch : Response
{
	// Token: 0x06002188 RID: 8584 RVA: 0x000CAECB File Offset: 0x000C90CB
	public ResponseFishingFishCatch()
	{
		this.type = 39;
		this.cmd = 3;
	}

	// Token: 0x06002189 RID: 8585 RVA: 0x000CAEE2 File Offset: 0x000C90E2
	public ResponseFishingFishCatch(int playerID, int machineID)
	{
		this.type = 39;
		this.cmd = 3;
		this.playerID = playerID;
		this.machineID = machineID;
	}

	// Token: 0x04001DEC RID: 7660
	public int playerID;

	// Token: 0x04001DED RID: 7661
	public int machineID;
}
