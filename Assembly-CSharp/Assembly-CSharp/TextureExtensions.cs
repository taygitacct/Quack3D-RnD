using System;
using UnityEngine;

// Token: 0x02000720 RID: 1824
public static class TextureExtensions
{
	// Token: 0x060034B3 RID: 13491 RVA: 0x00171B84 File Offset: 0x0016FD84
	public static Texture2D AlphaBlend(this Texture2D bottom, Texture2D top)
	{
		if (bottom.width != top.width || bottom.height != top.height)
		{
			throw new InvalidOperationException("AlphaBlend only works with two equal sized images");
		}
		Color[] pixels = bottom.GetPixels();
		Color[] pixels2 = top.GetPixels();
		int num = pixels.Length;
		Color[] array = new Color[num];
		for (int i = 0; i < num; i++)
		{
			Color a = pixels[i];
			Color color = pixels2[i];
			Color color2 = Color.Lerp(a, color, color.a);
			color2.a = 1f;
			array[i] = color2;
		}
		Texture2D texture2D = new Texture2D(top.width, top.height);
		texture2D.SetPixels(array);
		texture2D.Apply(true);
		return texture2D;
	}
}
