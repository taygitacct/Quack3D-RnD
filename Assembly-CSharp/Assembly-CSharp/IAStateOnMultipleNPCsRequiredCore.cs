using System;

// Token: 0x0200008C RID: 140
public class IAStateOnMultipleNPCsRequiredCore : IARequiredCore
{
	// Token: 0x060002EC RID: 748 RVA: 0x00011924 File Offset: 0x0000FB24
	public IAStateOnMultipleNPCsRequiredCore(NPCSpawn[] spawns)
	{
		if (spawns == null || spawns.Length < 1)
		{
			return;
		}
		this.Spawns = spawns;
		NPCSpawn[] spawns2 = this.Spawns;
		for (int i = 0; i < spawns2.Length; i++)
		{
			spawns2[i].StateUpdated += this.Machine_StateUpdated;
		}
	}

	// Token: 0x060002ED RID: 749 RVA: 0x00011971 File Offset: 0x0000FB71
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002EE RID: 750 RVA: 0x0001197C File Offset: 0x0000FB7C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.Spawns == null)
		{
			return false;
		}
		bool flag = true;
		NPCSpawn[] spawns = this.Spawns;
		for (int i = 0; i < spawns.Length; i++)
		{
			if (spawns[i].State != this.State)
			{
				flag = false;
			}
		}
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002EF RID: 751 RVA: 0x000119CC File Offset: 0x0000FBCC
	protected override void Finalize()
	{
		try
		{
			if (this.Spawns != null && this.Spawns.Length != 0)
			{
				NPCSpawn[] spawns = this.Spawns;
				for (int i = 0; i < spawns.Length; i++)
				{
					spawns[i].StateUpdated -= this.Machine_StateUpdated;
				}
			}
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x04000253 RID: 595
	public int[] NPCSpawnIDs;

	// Token: 0x04000254 RID: 596
	public NPCSpawn[] Spawns;

	// Token: 0x04000255 RID: 597
	public byte State;

	// Token: 0x04000256 RID: 598
	public bool Not;
}
