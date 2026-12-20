using System;
using UnityEngine;

// Token: 0x02000106 RID: 262
[AddComponentMenu("Interactivity/Requirements/IA NPC Aggro Required")]
public class IANPCAggroRequired : InteractionRequirement
{
	// Token: 0x0600045A RID: 1114 RVA: 0x00015A6F File Offset: 0x00013C6F
	public void Awake()
	{
		if (this.Spawn != null)
		{
			this.Spawn.StateUpdated += this.Machine_StateUpdated;
		}
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x00015A96 File Offset: 0x00013C96
	public void OnDestroy()
	{
		if (this.Spawn != null)
		{
			this.Spawn.StateUpdated -= this.Machine_StateUpdated;
		}
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x00015ABD File Offset: 0x00013CBD
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x00015AC8 File Offset: 0x00013CC8
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.Spawn == null)
		{
			return false;
		}
		NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.Spawn.ID);
		return npcBySpawnId != null && npcBySpawnId.HasAggro() == this.HasAggro;
	}

	// Token: 0x0400035F RID: 863
	public NPCSpawn Spawn;

	// Token: 0x04000360 RID: 864
	public int NPCSpawnID;

	// Token: 0x04000361 RID: 865
	public bool HasAggro;
}
