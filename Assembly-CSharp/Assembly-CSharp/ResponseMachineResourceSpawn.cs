using System;
using System.Collections.Generic;
using StatCurves;

// Token: 0x0200051B RID: 1307
public class ResponseMachineResourceSpawn : Response
{
	// Token: 0x060021D5 RID: 8661 RVA: 0x000CB690 File Offset: 0x000C9890
	public ResponseMachineResourceSpawn()
	{
		this.type = 19;
		this.cmd = 23;
	}

	// Token: 0x060021D6 RID: 8662 RVA: 0x000CB6A8 File Offset: 0x000C98A8
	public ResponseMachineResourceSpawn(int machineID, int totalUsages, int usages, int nodeID, RarityType rarity, int tradeSkillLevel, string requirements, List<int> dropIDs)
	{
		this.type = 19;
		this.cmd = 23;
		this.machineID = machineID;
		this.totalUsages = totalUsages;
		this.usages = usages;
		this.nodeID = nodeID;
		this.rarity = rarity;
		this.tradeSkillLevel = tradeSkillLevel;
		this.requirements = requirements;
		this.dropIDs = dropIDs;
	}

	// Token: 0x04001EBB RID: 7867
	public int machineID;

	// Token: 0x04001EBC RID: 7868
	public int totalUsages;

	// Token: 0x04001EBD RID: 7869
	public int usages;

	// Token: 0x04001EBE RID: 7870
	public int nodeID;

	// Token: 0x04001EBF RID: 7871
	public RarityType rarity;

	// Token: 0x04001EC0 RID: 7872
	public int tradeSkillLevel;

	// Token: 0x04001EC1 RID: 7873
	public string requirements;

	// Token: 0x04001EC2 RID: 7874
	public List<int> dropIDs;
}
