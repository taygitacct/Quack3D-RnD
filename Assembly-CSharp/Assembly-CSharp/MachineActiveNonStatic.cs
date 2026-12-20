using System;
using UnityEngine;

// Token: 0x0200016B RID: 363
public class MachineActiveNonStatic : MachineActive, INonStatic
{
	// Token: 0x17000045 RID: 69
	// (get) Token: 0x0600056C RID: 1388 RVA: 0x00018703 File Offset: 0x00016903
	// (set) Token: 0x0600056D RID: 1389 RVA: 0x00018710 File Offset: 0x00016910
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

	// Token: 0x17000046 RID: 70
	// (get) Token: 0x0600056E RID: 1390 RVA: 0x0001871E File Offset: 0x0001691E
	// (set) Token: 0x0600056F RID: 1391 RVA: 0x00018726 File Offset: 0x00016926
	public Transform parent { get; set; }

	// Token: 0x17000047 RID: 71
	// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001872F File Offset: 0x0001692F
	public Transform Target
	{
		get
		{
			return base.TargetTransform;
		}
	}
}
