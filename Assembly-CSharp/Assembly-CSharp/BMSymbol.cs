using System;
using UnityEngine;

// Token: 0x020001F8 RID: 504
[Serializable]
public class BMSymbol
{
	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060009D2 RID: 2514 RVA: 0x000339D7 File Offset: 0x00031BD7
	public int length
	{
		get
		{
			if (this.mLength == 0)
			{
				this.mLength = this.sequence.Length;
			}
			return this.mLength;
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x060009D3 RID: 2515 RVA: 0x000339F8 File Offset: 0x00031BF8
	public int offsetX
	{
		get
		{
			return this.mOffsetX;
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00033A00 File Offset: 0x00031C00
	public int offsetY
	{
		get
		{
			return this.mOffsetY;
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00033A08 File Offset: 0x00031C08
	public int width
	{
		get
		{
			return this.mWidth;
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00033A10 File Offset: 0x00031C10
	public int height
	{
		get
		{
			return this.mHeight;
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00033A18 File Offset: 0x00031C18
	public int advance
	{
		get
		{
			return this.mAdvance;
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00033A20 File Offset: 0x00031C20
	public Rect uvRect
	{
		get
		{
			return this.mUV;
		}
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x00033A28 File Offset: 0x00031C28
	public void MarkAsChanged()
	{
		this.mIsValid = false;
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x00033A34 File Offset: 0x00031C34
	public bool Validate(INGUIAtlas atlas)
	{
		if (atlas == null)
		{
			return false;
		}
		if (!this.mIsValid)
		{
			if (string.IsNullOrEmpty(this.spriteName))
			{
				return false;
			}
			this.mSprite = atlas.GetSprite(this.spriteName);
			Texture texture = atlas.texture;
			if (this.mSprite != null)
			{
				if (texture == null)
				{
					this.mSprite = null;
				}
				else
				{
					this.mUV = new Rect((float)this.mSprite.x, (float)this.mSprite.y, (float)this.mSprite.width, (float)this.mSprite.height);
					this.mUV = NGUIMath.ConvertToTexCoords(this.mUV, texture.width, texture.height);
					this.mOffsetX = this.mSprite.paddingLeft;
					this.mOffsetY = this.mSprite.paddingTop;
					this.mWidth = this.mSprite.width;
					this.mHeight = this.mSprite.height;
					this.mAdvance = this.mSprite.width + (this.mSprite.paddingLeft + this.mSprite.paddingRight);
					this.mIsValid = true;
				}
			}
		}
		return this.mSprite != null;
	}

	// Token: 0x04000860 RID: 2144
	public string sequence;

	// Token: 0x04000861 RID: 2145
	public string spriteName;

	// Token: 0x04000862 RID: 2146
	private UISpriteData mSprite;

	// Token: 0x04000863 RID: 2147
	private bool mIsValid;

	// Token: 0x04000864 RID: 2148
	private int mLength;

	// Token: 0x04000865 RID: 2149
	private int mOffsetX;

	// Token: 0x04000866 RID: 2150
	private int mOffsetY;

	// Token: 0x04000867 RID: 2151
	private int mWidth;

	// Token: 0x04000868 RID: 2152
	private int mHeight;

	// Token: 0x04000869 RID: 2153
	private int mAdvance;

	// Token: 0x0400086A RID: 2154
	private Rect mUV;
}
