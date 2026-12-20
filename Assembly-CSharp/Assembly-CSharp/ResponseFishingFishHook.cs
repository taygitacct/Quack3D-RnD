using System;
using StatCurves;

// Token: 0x020004E7 RID: 1255
public class ResponseFishingFishHook : Response
{
	// Token: 0x0600218A RID: 8586 RVA: 0x000CAF07 File Offset: 0x000C9107
	public ResponseFishingFishHook()
	{
		this.type = 39;
		this.cmd = 4;
	}

	// Token: 0x0600218B RID: 8587 RVA: 0x000CAF1E File Offset: 0x000C911E
	public ResponseFishingFishHook(int playerID, int machineID, RarityType rarity)
	{
		this.type = 39;
		this.cmd = 4;
		this.playerID = playerID;
		this.machineID = machineID;
		this.rarity = rarity;
	}

	// Token: 0x04001DEE RID: 7662
	public int playerID;

	// Token: 0x04001DEF RID: 7663
	public int machineID;

	// Token: 0x04001DF0 RID: 7664
	public RarityType rarity;
}
