using System;
using UnityEngine;

// Token: 0x0200070C RID: 1804
public class NonStatic : MonoBehaviour, INonStatic
{
	// Token: 0x17000507 RID: 1287
	// (get) Token: 0x0600344C RID: 13388 RVA: 0x0016FC45 File Offset: 0x0016DE45
	// (set) Token: 0x0600344D RID: 13389 RVA: 0x0016FC52 File Offset: 0x0016DE52
	public Transform transformParent
	{
		get
		{
			return base.transform.parent;
		}
		set
		{
			base.transform.parent = value;
		}
	}

	// Token: 0x17000508 RID: 1288
	// (get) Token: 0x0600344E RID: 13390 RVA: 0x0016FC60 File Offset: 0x0016DE60
	// (set) Token: 0x0600344F RID: 13391 RVA: 0x0016FC68 File Offset: 0x0016DE68
	public Transform parent { get; set; }

	// Token: 0x17000509 RID: 1289
	// (get) Token: 0x06003450 RID: 13392 RVA: 0x0016FC71 File Offset: 0x0016DE71
	public Transform Target
	{
		get
		{
			return base.transform;
		}
	}
}
