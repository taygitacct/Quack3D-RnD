using System;
using UnityEngine;

// Token: 0x02000113 RID: 275
[AddComponentMenu("Interaction/Requirements/IA Player Team ID Required")]
public class IAPlayerTeamIDRequired : InteractionRequirement
{
	// Token: 0x06000491 RID: 1169 RVA: 0x0001637E File Offset: 0x0001457E
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Entities.Instance.me.teamID == this.teamID;
	}

	// Token: 0x0400037F RID: 895
	public int teamID;
}
