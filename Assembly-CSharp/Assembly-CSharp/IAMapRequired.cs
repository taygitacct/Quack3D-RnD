using System;
using UnityEngine;

// Token: 0x02000104 RID: 260
[AddComponentMenu("Interactivity/Requirements/IA Map Required")]
public class IAMapRequired : InteractionRequirement
{
	// Token: 0x06000453 RID: 1107 RVA: 0x00015938 File Offset: 0x00013B38
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = Game.Instance.AreaData.id == this.MapID;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0400035B RID: 859
	public int MapID;

	// Token: 0x0400035C RID: 860
	public bool Not;
}
