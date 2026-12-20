using System;
using UnityEngine;

// Token: 0x02000183 RID: 387
public class MachineStateNonStatic : MachineState, INonStatic
{
	// Token: 0x1700004D RID: 77
	// (get) Token: 0x0600060D RID: 1549 RVA: 0x0001BF2B File Offset: 0x0001A12B
	// (set) Token: 0x0600060E RID: 1550 RVA: 0x0001BF38 File Offset: 0x0001A138
	public Transform transformParent
	{
		get
		{
			return base.TargetTransform.parent;
		}
		set
		{
			base.TargetTransform.parent = value;
		}
	}

	// Token: 0x1700004E RID: 78
	// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001BF46 File Offset: 0x0001A146
	// (set) Token: 0x06000610 RID: 1552 RVA: 0x0001BF4E File Offset: 0x0001A14E
	public Transform parent { get; set; }

	// Token: 0x1700004F RID: 79
	// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001BF57 File Offset: 0x0001A157
	public Transform Target
	{
		get
		{
			return base.TargetTransform;
		}
	}
}
