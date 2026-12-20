using System;

// Token: 0x020004E8 RID: 1256
public class ResponseFishingFishRelease : Response
{
	// Token: 0x0600218C RID: 8588 RVA: 0x000CAF4A File Offset: 0x000C914A
	public ResponseFishingFishRelease()
	{
		this.type = 39;
		this.cmd = 5;
	}

	// Token: 0x0600218D RID: 8589 RVA: 0x000CAF61 File Offset: 0x000C9161
	public ResponseFishingFishRelease(int playerID, int machineID)
	{
		this.type = 39;
		this.cmd = 5;
		this.playerID = playerID;
		this.machineID = machineID;
	}

	// Token: 0x04001DF1 RID: 7665
	public int playerID;

	// Token: 0x04001DF2 RID: 7666
	public int machineID;
}
