using System;
using UnityEngine;

// Token: 0x020005CB RID: 1483
public class DropSurface : MonoBehaviour
{
	// Token: 0x06002523 RID: 9507 RVA: 0x000D9EB8 File Offset: 0x000D80B8
	private void Start()
	{
		if (this.Container == null)
		{
			this.Container = base.transform.parent;
		}
	}

	// Token: 0x17000458 RID: 1112
	// (get) Token: 0x06002524 RID: 9508 RVA: 0x000D9ED9 File Offset: 0x000D80D9
	public DropSurfaceType Type
	{
		get
		{
			return this.type;
		}
	}

	// Token: 0x0400232C RID: 9004
	public Transform Container;

	// Token: 0x0400232D RID: 9005
	protected DropSurfaceType type;
}
