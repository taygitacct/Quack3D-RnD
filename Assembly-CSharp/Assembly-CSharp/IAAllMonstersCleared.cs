using System;
using UnityEngine;

// Token: 0x020000F3 RID: 243
[AddComponentMenu("Interactivity/Requirements/IA All Monsters Cleared")]
public class IAAllMonstersCleared : InteractionRequirement
{
	// Token: 0x06000400 RID: 1024 RVA: 0x00014C16 File Offset: 0x00012E16
	public void Awake()
	{
		NPC.AnyNPCStateUpdated += base.OnRequirementUpdate;
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00014C29 File Offset: 0x00012E29
	public void OnDestroy()
	{
		NPC.AnyNPCStateUpdated -= base.OnRequirementUpdate;
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x00014C3C File Offset: 0x00012E3C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		foreach (NPC npc in Entities.Instance.NpcList)
		{
			if ((npc.react == Entity.Reaction.Hostile || npc.react == Entity.Reaction.Neutral) && npc.serverState != Entity.State.Dead)
			{
				return false;
			}
		}
		return true;
	}
}
