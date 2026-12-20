using System;
using System.Collections.Generic;

// Token: 0x020001F7 RID: 503
[Serializable]
public class BMGlyph
{
	// Token: 0x060009CE RID: 2510 RVA: 0x00033844 File Offset: 0x00031A44
	public int GetKerning(int previousChar)
	{
		if (this.kerning != null && previousChar != 0)
		{
			int i = 0;
			int count = this.kerning.Count;
			while (i < count)
			{
				if (this.kerning[i] == previousChar)
				{
					return this.kerning[i + 1];
				}
				i += 2;
			}
		}
		return 0;
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x00033894 File Offset: 0x00031A94
	public void SetKerning(int previousChar, int amount)
	{
		if (this.kerning == null)
		{
			this.kerning = new List<int>();
		}
		for (int i = 0; i < this.kerning.Count; i += 2)
		{
			if (this.kerning[i] == previousChar)
			{
				this.kerning[i + 1] = amount;
				return;
			}
		}
		this.kerning.Add(previousChar);
		this.kerning.Add(amount);
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x00033904 File Offset: 0x00031B04
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		int num = this.x + this.width;
		int num2 = this.y + this.height;
		if (this.x < xMin)
		{
			int num3 = xMin - this.x;
			this.x += num3;
			this.width -= num3;
			this.offsetX += num3;
		}
		if (this.y < yMin)
		{
			int num4 = yMin - this.y;
			this.y += num4;
			this.height -= num4;
			this.offsetY += num4;
		}
		if (num > xMax)
		{
			this.width -= num - xMax;
		}
		if (num2 > yMax)
		{
			this.height -= num2 - yMax;
		}
	}

	// Token: 0x04000856 RID: 2134
	public int index;

	// Token: 0x04000857 RID: 2135
	public int x;

	// Token: 0x04000858 RID: 2136
	public int y;

	// Token: 0x04000859 RID: 2137
	public int width;

	// Token: 0x0400085A RID: 2138
	public int height;

	// Token: 0x0400085B RID: 2139
	public int offsetX;

	// Token: 0x0400085C RID: 2140
	public int offsetY;

	// Token: 0x0400085D RID: 2141
	public int advance;

	// Token: 0x0400085E RID: 2142
	public int channel;

	// Token: 0x0400085F RID: 2143
	public List<int> kerning;
}
