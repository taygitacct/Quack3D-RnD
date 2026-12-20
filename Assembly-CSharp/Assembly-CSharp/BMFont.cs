using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001F6 RID: 502
[Serializable]
public class BMFont
{
	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x060009BC RID: 2492 RVA: 0x0003369A File Offset: 0x0003189A
	public bool isValid
	{
		get
		{
			return this.mSaved.Count > 0;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x060009BD RID: 2493 RVA: 0x000336AA File Offset: 0x000318AA
	// (set) Token: 0x060009BE RID: 2494 RVA: 0x000336B2 File Offset: 0x000318B2
	public int charSize
	{
		get
		{
			return this.mSize;
		}
		set
		{
			this.mSize = value;
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x060009BF RID: 2495 RVA: 0x000336BB File Offset: 0x000318BB
	// (set) Token: 0x060009C0 RID: 2496 RVA: 0x000336C3 File Offset: 0x000318C3
	public int baseOffset
	{
		get
		{
			return this.mBase;
		}
		set
		{
			this.mBase = value;
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x060009C1 RID: 2497 RVA: 0x000336CC File Offset: 0x000318CC
	// (set) Token: 0x060009C2 RID: 2498 RVA: 0x000336D4 File Offset: 0x000318D4
	public int texWidth
	{
		get
		{
			return this.mWidth;
		}
		set
		{
			this.mWidth = value;
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x060009C3 RID: 2499 RVA: 0x000336DD File Offset: 0x000318DD
	// (set) Token: 0x060009C4 RID: 2500 RVA: 0x000336E5 File Offset: 0x000318E5
	public int texHeight
	{
		get
		{
			return this.mHeight;
		}
		set
		{
			this.mHeight = value;
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x060009C5 RID: 2501 RVA: 0x000336EE File Offset: 0x000318EE
	public int glyphCount
	{
		get
		{
			if (!this.isValid)
			{
				return 0;
			}
			return this.mSaved.Count;
		}
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00033705 File Offset: 0x00031905
	// (set) Token: 0x060009C7 RID: 2503 RVA: 0x0003370D File Offset: 0x0003190D
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			this.mSpriteName = value;
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00033716 File Offset: 0x00031916
	public List<BMGlyph> glyphs
	{
		get
		{
			return this.mSaved;
		}
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x00033720 File Offset: 0x00031920
	public BMGlyph GetGlyph(int index, bool createIfMissing)
	{
		BMGlyph bmglyph = null;
		if (this.mDict.Count == 0)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph2 = this.mSaved[i];
				this.mDict.Add(bmglyph2.index, bmglyph2);
				i++;
			}
		}
		if (!this.mDict.TryGetValue(index, out bmglyph) && createIfMissing)
		{
			bmglyph = new BMGlyph();
			bmglyph.index = index;
			this.mSaved.Add(bmglyph);
			this.mDict.Add(index, bmglyph);
		}
		return bmglyph;
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x000337AF File Offset: 0x000319AF
	public BMGlyph GetGlyph(int index)
	{
		return this.GetGlyph(index, false);
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x000337B9 File Offset: 0x000319B9
	public void Clear()
	{
		this.mDict.Clear();
		this.mSaved.Clear();
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x000337D4 File Offset: 0x000319D4
	public void Trim(int xMin, int yMin, int xMax, int yMax)
	{
		if (this.isValid)
		{
			int i = 0;
			int count = this.mSaved.Count;
			while (i < count)
			{
				BMGlyph bmglyph = this.mSaved[i];
				if (bmglyph != null)
				{
					bmglyph.Trim(xMin, yMin, xMax, yMax);
				}
				i++;
			}
		}
	}

	// Token: 0x0400084F RID: 2127
	[HideInInspector]
	[SerializeField]
	private int mSize = 16;

	// Token: 0x04000850 RID: 2128
	[HideInInspector]
	[SerializeField]
	private int mBase;

	// Token: 0x04000851 RID: 2129
	[HideInInspector]
	[SerializeField]
	private int mWidth;

	// Token: 0x04000852 RID: 2130
	[HideInInspector]
	[SerializeField]
	private int mHeight;

	// Token: 0x04000853 RID: 2131
	[HideInInspector]
	[SerializeField]
	private string mSpriteName;

	// Token: 0x04000854 RID: 2132
	[HideInInspector]
	[SerializeField]
	private List<BMGlyph> mSaved = new List<BMGlyph>();

	// Token: 0x04000855 RID: 2133
	private Dictionary<int, BMGlyph> mDict = new Dictionary<int, BMGlyph>();
}
