using System;
using UnityEngine;

// Token: 0x02000728 RID: 1832
public static class Vector3Extensions
{
	// Token: 0x060034E9 RID: 13545 RVA: 0x00172AA8 File Offset: 0x00170CA8
	public static Vector2 xy(this Vector3 aVector)
	{
		return new Vector2(aVector.x, aVector.y);
	}

	// Token: 0x060034EA RID: 13546 RVA: 0x00172ABB File Offset: 0x00170CBB
	public static Vector2 xz(this Vector3 aVector)
	{
		return new Vector2(aVector.x, aVector.z);
	}

	// Token: 0x060034EB RID: 13547 RVA: 0x00172ACE File Offset: 0x00170CCE
	public static Vector2 yz(this Vector3 aVector)
	{
		return new Vector2(aVector.y, aVector.z);
	}

	// Token: 0x060034EC RID: 13548 RVA: 0x00172AE1 File Offset: 0x00170CE1
	public static Vector2 yx(this Vector3 aVector)
	{
		return new Vector2(aVector.y, aVector.x);
	}

	// Token: 0x060034ED RID: 13549 RVA: 0x00172AF4 File Offset: 0x00170CF4
	public static Vector2 zx(this Vector3 aVector)
	{
		return new Vector2(aVector.z, aVector.x);
	}

	// Token: 0x060034EE RID: 13550 RVA: 0x00172B07 File Offset: 0x00170D07
	public static Vector2 zy(this Vector3 aVector)
	{
		return new Vector2(aVector.z, aVector.y);
	}
}
