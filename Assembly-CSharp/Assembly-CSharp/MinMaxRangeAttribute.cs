using System;
using UnityEngine;

// Token: 0x020001FD RID: 509
public class MinMaxRangeAttribute : PropertyAttribute
{
	// Token: 0x06000A36 RID: 2614 RVA: 0x00035CF4 File Offset: 0x00033EF4
	public MinMaxRangeAttribute(float minLimit, float maxLimit)
	{
		this.minLimit = minLimit;
		this.maxLimit = maxLimit;
	}

	// Token: 0x04000885 RID: 2181
	public float minLimit;

	// Token: 0x04000886 RID: 2182
	public float maxLimit;
}
