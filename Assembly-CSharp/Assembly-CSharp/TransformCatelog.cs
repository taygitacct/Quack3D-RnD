using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000722 RID: 1826
public class TransformCatelog : Dictionary<string, Transform>
{
	// Token: 0x060034BA RID: 13498 RVA: 0x00171D1F File Offset: 0x0016FF1F
	public TransformCatelog()
	{
	}

	// Token: 0x060034BB RID: 13499 RVA: 0x00171D27 File Offset: 0x0016FF27
	public TransformCatelog(Transform transform)
	{
		this.Catelog(transform);
	}

	// Token: 0x060034BC RID: 13500 RVA: 0x00171D38 File Offset: 0x0016FF38
	private void Catelog(Transform transform)
	{
		if (!base.ContainsKey(transform.name))
		{
			base.Add(transform.name, transform);
		}
		foreach (object obj in transform)
		{
			Transform transform2 = (Transform)obj;
			this.Catelog(transform2);
		}
	}
}
