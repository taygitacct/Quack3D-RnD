using System;
using UnityEngine;

// Token: 0x02000366 RID: 870
public class AEVector3
{
	// Token: 0x06001D3C RID: 7484 RVA: 0x000B6F7C File Offset: 0x000B517C
	public AEVector3()
	{
	}

	// Token: 0x06001D3D RID: 7485 RVA: 0x000B6F84 File Offset: 0x000B5184
	public AEVector3(float x, float y, float z)
	{
		this.X = x;
		this.Y = y;
		this.Z = z;
	}

	// Token: 0x06001D3E RID: 7486 RVA: 0x000B6FA1 File Offset: 0x000B51A1
	public AEVector3(Vector3 vector3)
	{
		this.X = vector3.x;
		this.Y = vector3.y;
		this.Z = vector3.z;
	}

	// Token: 0x06001D3F RID: 7487 RVA: 0x000B6FD0 File Offset: 0x000B51D0
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"(x:",
			this.X.ToString(),
			", y:",
			this.Y.ToString(),
			", z:",
			this.Z.ToString(),
			")"
		});
	}

	// Token: 0x06001D40 RID: 7488 RVA: 0x000B7032 File Offset: 0x000B5232
	public float getMagnitude()
	{
		return Mathf.Pow(Mathf.Pow(this.X, 2f) + Mathf.Pow(this.Y, 2f) + Mathf.Pow(this.Z, 2f), 0.5f);
	}

	// Token: 0x06001D41 RID: 7489 RVA: 0x000B7070 File Offset: 0x000B5270
	public float getMagnitudeSqr()
	{
		return Mathf.Pow(this.X, 2f) + Mathf.Pow(this.Y, 2f) + Mathf.Pow(this.Z, 2f);
	}

	// Token: 0x06001D42 RID: 7490 RVA: 0x000B70A4 File Offset: 0x000B52A4
	public static AEVector3 operator -(AEVector3 v1, AEVector3 v2)
	{
		return new AEVector3(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
	}

	// Token: 0x06001D43 RID: 7491 RVA: 0x000B70D2 File Offset: 0x000B52D2
	public static AEVector3 operator +(AEVector3 v1, AEVector3 v2)
	{
		return new AEVector3(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
	}

	// Token: 0x06001D44 RID: 7492 RVA: 0x000B7100 File Offset: 0x000B5300
	public static AEVector3 Min(AEVector3 v1, AEVector3 v2)
	{
		return new AEVector3(Mathf.Min(v1.X, v2.X), Mathf.Min(v1.Y, v2.Y), Mathf.Min(v1.Z, v2.Z));
	}

	// Token: 0x06001D45 RID: 7493 RVA: 0x000B713A File Offset: 0x000B533A
	public static AEVector3 Max(AEVector3 v1, AEVector3 v2)
	{
		return new AEVector3(Mathf.Max(v1.X, v2.X), Mathf.Max(v1.Y, v2.Y), Mathf.Max(v1.Z, v2.Z));
	}

	// Token: 0x0400168F RID: 5775
	public float X;

	// Token: 0x04001690 RID: 5776
	public float Y;

	// Token: 0x04001691 RID: 5777
	public float Z;
}
