using System;
using UnityEngine;

// Token: 0x020000FE RID: 254
[AddComponentMenu("Interactivity/Requirements/IA Entity State Required")]
public class IAEntityStateRequired : InteractionRequirement
{
	// Token: 0x06000437 RID: 1079 RVA: 0x000153A4 File Offset: 0x000135A4
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = Entities.Instance.me.serverState == this.EntityState;
		if (this.not)
		{
			flag = !flag;
		}
		return flag;
	}

	// Token: 0x0400034C RID: 844
	public Entity.State EntityState;

	// Token: 0x0400034D RID: 845
	public bool not;
}
