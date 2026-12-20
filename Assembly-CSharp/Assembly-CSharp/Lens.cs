using System;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class Lens
{
	// Token: 0x0600010F RID: 271 RVA: 0x00009512 File Offset: 0x00007712
	public Lens(string name, int length, float vfov, float offset)
	{
		this.name = name;
		this.length = length;
		this.vfov = vfov;
		this.offset = offset;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00009538 File Offset: 0x00007738
	public static float GetHorizontalFOV(float aspectRatio, float vertical)
	{
		float num = vertical * 0.017453292f;
		return 2f * Mathf.Atan(Mathf.Tan(num / 2f) * aspectRatio) * 57.29578f;
	}

	// Token: 0x040000FB RID: 251
	public string name;

	// Token: 0x040000FC RID: 252
	public int length;

	// Token: 0x040000FD RID: 253
	public float vfov;

	// Token: 0x040000FE RID: 254
	public float offset;
}
