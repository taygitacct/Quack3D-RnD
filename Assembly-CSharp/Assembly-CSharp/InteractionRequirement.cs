using System;
using UnityEngine;

// Token: 0x02000122 RID: 290
public class InteractionRequirement : MonoBehaviour
{
	// Token: 0x14000005 RID: 5
	// (add) Token: 0x060004D2 RID: 1234 RVA: 0x00016CF4 File Offset: 0x00014EF4
	// (remove) Token: 0x060004D3 RID: 1235 RVA: 0x00016D2C File Offset: 0x00014F2C
	public event Action Updated;

	// Token: 0x060004D4 RID: 1236 RVA: 0x00016D61 File Offset: 0x00014F61
	protected void OnRequirementUpdate()
	{
		Action updated = this.Updated;
		if (updated == null)
		{
			return;
		}
		updated();
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x00016D73 File Offset: 0x00014F73
	public virtual bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return true;
	}
}
