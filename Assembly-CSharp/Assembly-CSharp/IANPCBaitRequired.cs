using System;
using UnityEngine;

// Token: 0x02000107 RID: 263
[AddComponentMenu("Interactivity/Requirements/IA NPC Bait Required")]
public class IANPCBaitRequired : InteractionRequirement
{
	// Token: 0x0600045F RID: 1119 RVA: 0x00015B16 File Offset: 0x00013D16
	public void Awake()
	{
		this.spawn.BaitUpdated += base.OnRequirementUpdate;
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x00015B2F File Offset: 0x00013D2F
	public void OnDestroy()
	{
		this.spawn.BaitUpdated -= base.OnRequirementUpdate;
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x00015B48 File Offset: 0x00013D48
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.spawn.ID);
		return npcBySpawnId != null && npcBySpawnId.BaitState == this.baitState;
	}

	// Token: 0x04000362 RID: 866
	public NPCSpawn spawn;

	// Token: 0x04000363 RID: 867
	public bool baitState;
}
