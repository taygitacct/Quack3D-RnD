using System;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class SmoothRandom
{
	// Token: 0x060000BC RID: 188 RVA: 0x00007EE0 File Offset: 0x000060E0
	public static Vector3 GetVector3(float speed)
	{
		float x = Time.time * 0.01f * speed;
		return new Vector3(SmoothRandom.Get().HybridMultifractal(x, 15.73f, 0f), SmoothRandom.Get().HybridMultifractal(x, 63.94f, 0f), SmoothRandom.Get().HybridMultifractal(x, 0.2f, 0f));
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00007F40 File Offset: 0x00006140
	public static float Get(float speed)
	{
		float num = Time.time * 0.01f * speed;
		return SmoothRandom.Get().HybridMultifractal(num * 0.01f, 15.7f, 0.65f);
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00007F76 File Offset: 0x00006176
	private static FractalNoise Get()
	{
		if (SmoothRandom.s_Noise == null)
		{
			SmoothRandom.s_Noise = new FractalNoise(1.27f, 2.04f, 8.36f);
		}
		return SmoothRandom.s_Noise;
	}

	// Token: 0x040000C7 RID: 199
	private static FractalNoise s_Noise;
}
