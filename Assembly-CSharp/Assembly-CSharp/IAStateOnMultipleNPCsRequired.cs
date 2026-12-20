using System;

// Token: 0x0200011C RID: 284
public class IAStateOnMultipleNPCsRequired : InteractionRequirement
{
	// Token: 0x060004B8 RID: 1208 RVA: 0x00016858 File Offset: 0x00014A58
	public void Awake()
	{
		if (this.Spawns != null && this.Spawns.Length != 0)
		{
			foreach (NPCSpawn npcspawn in this.Spawns)
			{
				npcspawn.StateUpdated -= this.Machine_StateUpdated;
				npcspawn.StateUpdated += this.Machine_StateUpdated;
			}
		}
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x000168B4 File Offset: 0x00014AB4
	public void OnDestroy()
	{
		if (this.Spawns != null && this.Spawns.Length != 0)
		{
			foreach (NPCSpawn npcspawn in this.Spawns)
			{
				if (npcspawn != null)
				{
					npcspawn.StateUpdated -= this.Machine_StateUpdated;
				}
			}
		}
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x00016906 File Offset: 0x00014B06
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x00016910 File Offset: 0x00014B10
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

	// Token: 0x04000391 RID: 913
	public int[] NPCSpawnIDs;

	// Token: 0x04000392 RID: 914
	public NPCSpawn[] Spawns;

	// Token: 0x04000393 RID: 915
	public byte State;

	// Token: 0x04000394 RID: 916
	public bool Not;
}
