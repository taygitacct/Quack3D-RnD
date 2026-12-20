using System;
using UnityEngine;

// Token: 0x020003E9 RID: 1001
public class ComVector3
{
	// Token: 0x06002041 RID: 8257 RVA: 0x000C85A2 File Offset: 0x000C67A2
	public ComVector3()
	{
	}

	// Token: 0x06002042 RID: 8258 RVA: 0x000C85AA File Offset: 0x000C67AA
	public ComVector3(Vector3 v)
	{
		this.x = v.x;
		this.y = v.y;
		this.z = v.z;
	}

	// Token: 0x06002043 RID: 8259 RVA: 0x000C85D6 File Offset: 0x000C67D6
	public ComVector3(float x, float y, float z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	// Token: 0x06002044 RID: 8260 RVA: 0x000C85F3 File Offset: 0x000C67F3
	public static implicit operator ComVector3(Vector3 v)
	{
		return new ComVector3(v);
	}

	// Token: 0x06002045 RID: 8261 RVA: 0x000C85FB File Offset: 0x000C67FB
	public static implicit operator Vector3(ComVector3 v)
	{
		return new Vector3(v.x, v.y, v.z);
	}

	// Token: 0x06002046 RID: 8262 RVA: 0x000C8614 File Offset: 0x000C6814
	public static ComVector3 operator +(ComVector3 a, ComVector3 b)
	{
		return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	// Token: 0x04001A22 RID: 6690
	public float x;

	// Token: 0x04001A23 RID: 6691
	public float y;

	// Token: 0x04001A24 RID: 6692
	public float z;
}
