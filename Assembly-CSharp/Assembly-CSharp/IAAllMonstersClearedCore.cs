using System;

// Token: 0x0200006B RID: 107
public class IAAllMonstersClearedCore : IARequiredCore
{
	// Token: 0x0600028C RID: 652 RVA: 0x00010864 File Offset: 0x0000EA64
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
