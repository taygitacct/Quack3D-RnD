using System;
using UnityEngine;

// Token: 0x020000FC RID: 252
[AddComponentMenu("Interactivity/Requirements/IA Distance Required")]
public class IADistanceRequired : InteractionRequirement
{
	// Token: 0x17000040 RID: 64
	// (set) Token: 0x0600042D RID: 1069 RVA: 0x00015225 File Offset: 0x00013425
	private bool setWithinDistance
	{
		set
		{
			if (this.withinDistance != value)
			{
				this.withinDistance = value;
				base.OnRequirementUpdate();
			}
		}
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x0001523D File Offset: 0x0001343D
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return this.withinDistance;
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x00015248 File Offset: 0x00013448
	public void Update()
	{
		float num = Vector3.Distance(base.transform.position, Entities.Instance.me.wrapper.transform.position);
		this.setWithinDistance = (num < this.Distance);
	}

	// Token: 0x04000348 RID: 840
	public float Distance = 7f;

	// Token: 0x04000349 RID: 841
	private bool withinDistance;
}
