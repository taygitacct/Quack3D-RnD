using System;
using UnityEngine;

// Token: 0x02000120 RID: 288
[AddComponentMenu("Interactivity/Requirements/IA User Required")]
public class IAUserRequired : InteractionRequirement
{
	// Token: 0x060004CC RID: 1228 RVA: 0x00016BC4 File Offset: 0x00014DC4
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = this.UserID == myPlayerData.UserID;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0400039C RID: 924
	public int UserID;

	// Token: 0x0400039D RID: 925
	public bool Not;
}
