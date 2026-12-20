using System;
using StatCurves;

// Token: 0x02000519 RID: 1305
public class ResponseMachineResourceInteract : Response
{
	// Token: 0x060021D2 RID: 8658 RVA: 0x000CB624 File Offset: 0x000C9824
	public ResponseMachineResourceInteract(int machineID, int primaryItemID, int rareItemID, RarityType rarity)
	{
		this.type = 19;
		this.cmd = 21;
		this.MachineID = machineID;
		this.PrimaryItemID = primaryItemID;
		this.RareItemID = rareItemID;
		this.Rarity = rarity;
	}

	// Token: 0x04001EB6 RID: 7862
	public int MachineID;

	// Token: 0x04001EB7 RID: 7863
	public int PrimaryItemID;

	// Token: 0x04001EB8 RID: 7864
	public int RareItemID;

	// Token: 0x04001EB9 RID: 7865
	public RarityType Rarity;
}
