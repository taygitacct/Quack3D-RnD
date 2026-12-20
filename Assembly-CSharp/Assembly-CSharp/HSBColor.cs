using System;
using UnityEngine;

// Token: 0x02000703 RID: 1795
[Serializable]
public class HSBColor
{
	// Token: 0x06003425 RID: 13349 RVA: 0x0016DD88 File Offset: 0x0016BF88
	public HSBColor()
	{
	}

	// Token: 0x06003426 RID: 13350 RVA: 0x0016DD90 File Offset: 0x0016BF90
	public HSBColor(float h, float s, float b, float a)
	{
		this.h = h;
		this.s = s;
		this.b = b;
		this.a = a;
	}

	// Token: 0x06003427 RID: 13351 RVA: 0x0016DDB5 File Offset: 0x0016BFB5
	public HSBColor(float h, float s, float b)
	{
		this.h = h;
		this.s = s;
		this.b = b;
		this.a = 1f;
	}

	// Token: 0x06003428 RID: 13352 RVA: 0x0016DDE0 File Offset: 0x0016BFE0
	public HSBColor(Color col)
	{
		HSBColor hsbcolor = HSBColor.FromColorB(col);
		this.h = hsbcolor.h;
		this.s = hsbcolor.s;
		this.b = hsbcolor.b;
		this.a = hsbcolor.a;
	}

	// Token: 0x06003429 RID: 13353 RVA: 0x0016DE2C File Offset: 0x0016C02C
	public static HSBColor FromColorB(Color color)
	{
		HSBColor hsbcolor = new HSBColor();
		float num = 0f;
		float r = color.r;
		float g = color.g;
		float num2 = color.b;
		float num3 = Mathf.Min(r, Mathf.Min(g, num2));
		float num4 = Mathf.Max(r, Mathf.Max(g, num2));
		float num5 = num4 - num3;
		float num6 = num4;
		float num7;
		if (num5 == 0f)
		{
			num = 0f;
			num7 = 0f;
		}
		else
		{
			num7 = num5 / num4;
			float num8 = ((num4 - r) / 6f + num5 / 2f) / num5;
			float num9 = ((num4 - g) / 6f + num5 / 2f) / num5;
			float num10 = ((num4 - num2) / 6f + num5 / 2f) / num5;
			if (r == num4)
			{
				num = num10 - num9;
			}
			else if (g == num4)
			{
				num = 0.33333334f + num8 - num10;
			}
			else if (num2 == num4)
			{
				num = 0.6666667f + num9 - num8;
			}
			if (num < 0f)
			{
				num += 1f;
			}
			if (num > 1f)
			{
				num -= 1f;
			}
		}
		hsbcolor.h = num;
		hsbcolor.s = num7;
		hsbcolor.b = num6;
		hsbcolor.a = color.a;
		return hsbcolor;
	}

	// Token: 0x0600342A RID: 13354 RVA: 0x0016DF74 File Offset: 0x0016C174
	public static Color ToColorB(HSBColor hsbColor)
	{
		Color result = default(Color);
		result.a = hsbColor.a;
		float num = hsbColor.h;
		float num2 = hsbColor.s;
		float num3 = hsbColor.b;
		if (num2 == 0f)
		{
			result.r = num3;
			result.g = num3;
			result.b = num3;
		}
		else
		{
			float num4 = num * 6f;
			if (num4 == 6f)
			{
				num4 = 0f;
			}
			int num5 = Mathf.FloorToInt(num4);
			float num6 = num3 * (1f - num2);
			float num7 = num3 * (1f - num2 * (num4 - (float)num5));
			float num8 = num3 * (1f - num2 * (1f - (num4 - (float)num5)));
			float r;
			float g;
			float num9;
			if ((float)num5 == 0f)
			{
				r = num3;
				g = num8;
				num9 = num6;
			}
			else if ((float)num5 == 1f)
			{
				r = num7;
				g = num3;
				num9 = num6;
			}
			else if ((float)num5 == 2f)
			{
				r = num6;
				g = num3;
				num9 = num8;
			}
			else if ((float)num5 == 3f)
			{
				r = num6;
				g = num7;
				num9 = num3;
			}
			else if ((float)num5 == 4f)
			{
				r = num8;
				g = num6;
				num9 = num3;
			}
			else
			{
				r = num3;
				g = num6;
				num9 = num7;
			}
			result.r = r;
			result.g = g;
			result.b = num9;
		}
		return result;
	}

	// Token: 0x0600342B RID: 13355 RVA: 0x0016E0C4 File Offset: 0x0016C2C4
	public static HSBColor AddOffset(HSBColor baseColor, HSBColor offset)
	{
		HSBColor hsbcolor = new HSBColor(baseColor.h, baseColor.s, baseColor.b, baseColor.a);
		float num = baseColor.h * 360f;
		num += offset.h * 360f;
		num %= 360f;
		num /= 360f;
		hsbcolor.h = num;
		hsbcolor.s = Mathf.Clamp01(baseColor.s + offset.s);
		hsbcolor.b = Mathf.Clamp01(baseColor.b + offset.b);
		return hsbcolor;
	}

	// Token: 0x0600342C RID: 13356 RVA: 0x0016E154 File Offset: 0x0016C354
	public static HSBColor FromColor(Color color)
	{
		HSBColor hsbcolor = new HSBColor(0f, 0f, 0f, color.a);
		float r = color.r;
		float g = color.g;
		float num = color.b;
		float num2 = Mathf.Max(r, Mathf.Max(g, num));
		if (num2 <= 0f)
		{
			return hsbcolor;
		}
		float num3 = Mathf.Min(r, Mathf.Min(g, num));
		float num4 = num2 - num3;
		if (num2 > num3)
		{
			if (g == num2)
			{
				hsbcolor.h = (num - r) / num4 * 60f + 120f;
			}
			else if (num == num2)
			{
				hsbcolor.h = (r - g) / num4 * 60f + 240f;
			}
			else if (num > g)
			{
				hsbcolor.h = (g - num) / num4 * 60f + 360f;
			}
			else
			{
				hsbcolor.h = (g - num) / num4 * 60f;
			}
			if (hsbcolor.h < 0f)
			{
				hsbcolor.h += 360f;
			}
		}
		else
		{
			hsbcolor.h = 0f;
		}
		hsbcolor.h *= 0.0027777778f;
		hsbcolor.s = num4 / num2 * 1f;
		hsbcolor.b = num2;
		return hsbcolor;
	}

	// Token: 0x0600342D RID: 13357 RVA: 0x0016E290 File Offset: 0x0016C490
	public static Color ToColor(HSBColor hsbColor)
	{
		float value = hsbColor.b;
		float value2 = hsbColor.b;
		float value3 = hsbColor.b;
		if (hsbColor.s != 0f)
		{
			float num = hsbColor.b;
			float num2 = hsbColor.b * hsbColor.s;
			float num3 = hsbColor.b - num2;
			float num4 = hsbColor.h * 360f;
			if (num4 < 60f)
			{
				value = num;
				value2 = num4 * num2 / 60f + num3;
				value3 = num3;
			}
			else if (num4 < 120f)
			{
				value = -(num4 - 120f) * num2 / 60f + num3;
				value2 = num;
				value3 = num3;
			}
			else if (num4 < 180f)
			{
				value = num3;
				value2 = num;
				value3 = (num4 - 120f) * num2 / 60f + num3;
			}
			else if (num4 < 240f)
			{
				value = num3;
				value2 = -(num4 - 240f) * num2 / 60f + num3;
				value3 = num;
			}
			else if (num4 < 300f)
			{
				value = (num4 - 240f) * num2 / 60f + num3;
				value2 = num3;
				value3 = num;
			}
			else if (num4 <= 360f)
			{
				value = num;
				value2 = num3;
				value3 = -(num4 - 360f) * num2 / 60f + num3;
			}
			else
			{
				value = 0f;
				value2 = 0f;
				value3 = 0f;
			}
		}
		return new Color(Mathf.Clamp01(value), Mathf.Clamp01(value2), Mathf.Clamp01(value3), hsbColor.a);
	}

	// Token: 0x0600342E RID: 13358 RVA: 0x0016E404 File Offset: 0x0016C604
	public Color ToColor()
	{
		return HSBColor.ToColor(this);
	}

	// Token: 0x0600342F RID: 13359 RVA: 0x0016E40C File Offset: 0x0016C60C
	public Color ToColorB()
	{
		return HSBColor.ToColorB(this);
	}

	// Token: 0x06003430 RID: 13360 RVA: 0x0016E414 File Offset: 0x0016C614
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"H:",
			this.h.ToString(),
			" S:",
			this.s.ToString(),
			" B:",
			this.b.ToString()
		});
	}

	// Token: 0x06003431 RID: 13361 RVA: 0x0016E470 File Offset: 0x0016C670
	public static HSBColor Lerp(HSBColor a, HSBColor b, float t)
	{
		float num;
		float num2;
		if (a.b == 0f)
		{
			num = b.h;
			num2 = b.s;
		}
		else if (b.b == 0f)
		{
			num = a.h;
			num2 = a.s;
		}
		else
		{
			if (a.s == 0f)
			{
				num = b.h;
			}
			else if (b.s == 0f)
			{
				num = a.h;
			}
			else
			{
				float num3;
				for (num3 = Mathf.LerpAngle(a.h * 360f, b.h * 360f, t); num3 < 0f; num3 += 360f)
				{
				}
				while (num3 > 360f)
				{
					num3 -= 360f;
				}
				num = num3 / 360f;
			}
			num2 = Mathf.Lerp(a.s, b.s, t);
		}
		return new HSBColor(num, num2, Mathf.Lerp(a.b, b.b, t), Mathf.Lerp(a.a, b.a, t));
	}

	// Token: 0x06003432 RID: 13362 RVA: 0x0016E574 File Offset: 0x0016C774
	public static void Test()
	{
		HSBColor hsbcolor = new HSBColor(Color.red);
		string str = "red: ";
		HSBColor hsbcolor2 = hsbcolor;
		Debug.Log(str + ((hsbcolor2 != null) ? hsbcolor2.ToString() : null));
		hsbcolor = new HSBColor(Color.green);
		string str2 = "green: ";
		HSBColor hsbcolor3 = hsbcolor;
		Debug.Log(str2 + ((hsbcolor3 != null) ? hsbcolor3.ToString() : null));
		hsbcolor = new HSBColor(Color.blue);
		string str3 = "blue: ";
		HSBColor hsbcolor4 = hsbcolor;
		Debug.Log(str3 + ((hsbcolor4 != null) ? hsbcolor4.ToString() : null));
		hsbcolor = new HSBColor(Color.grey);
		string str4 = "grey: ";
		HSBColor hsbcolor5 = hsbcolor;
		Debug.Log(str4 + ((hsbcolor5 != null) ? hsbcolor5.ToString() : null));
		hsbcolor = new HSBColor(Color.white);
		string str5 = "white: ";
		HSBColor hsbcolor6 = hsbcolor;
		Debug.Log(str5 + ((hsbcolor6 != null) ? hsbcolor6.ToString() : null));
		hsbcolor = new HSBColor(new Color(0.4f, 1f, 0.84f, 1f));
		string str6 = "0.4, 1f, 0.84: ";
		HSBColor hsbcolor7 = hsbcolor;
		Debug.Log(str6 + ((hsbcolor7 != null) ? hsbcolor7.ToString() : null));
		Debug.Log("164,82,84   .... 0.643137f, 0.321568f, 0.329411f  :" + HSBColor.ToColor(new HSBColor(new Color(0.643137f, 0.321568f, 0.329411f))).ToString());
	}

	// Token: 0x040031F9 RID: 12793
	public float h;

	// Token: 0x040031FA RID: 12794
	public float s;

	// Token: 0x040031FB RID: 12795
	public float b;

	// Token: 0x040031FC RID: 12796
	public float a;
}
