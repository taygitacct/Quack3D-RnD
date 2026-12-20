using System;
using UnityEngine;

// Token: 0x0200010C RID: 268
[AddComponentMenu("Interactivity/Requirements/IA NPC Reaction Required")]
public class IANPCReactionRequired : InteractionRequirement
{
	// Token: 0x06000473 RID: 1139 RVA: 0x00015E54 File Offset: 0x00014054
	public void Awake()
	{
		if (this.spawn != null)
		{
			this.spawn.StateUpdated += this.Machine_StateUpdated;
		}
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x00015E7B File Offset: 0x0001407B
	public void OnDestroy()
	{
		if (this.spawn != null)
		{
			this.spawn.StateUpdated -= this.Machine_StateUpdated;
		}
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x00015EA2 File Offset: 0x000140A2
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x00015EAC File Offset: 0x000140AC
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.spawn == null)
		{
			return false;
		}
		NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.spawn.ID);
		return npcBySpawnId != null && npcBySpawnId.react == this.reaction;
	}

	// Token: 0x04000371 RID: 881
	public NPCSpawn spawn;

	// Token: 0x04000372 RID: 882
	public int NPCSpawnID;

	// Token: 0x04000373 RID: 883
	public Entity.Reaction reaction;
}
