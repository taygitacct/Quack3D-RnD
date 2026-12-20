using System;

// Token: 0x02000236 RID: 566
[Serializable]
public class UISpriteData
{
	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000F73 RID: 3955 RVA: 0x0005AA01 File Offset: 0x00058C01
	public bool hasBorder
	{
		get
		{
			return (this.borderLeft | this.borderRight | this.borderTop | this.borderBottom) != 0;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06000F74 RID: 3956 RVA: 0x0005AA21 File Offset: 0x00058C21
	public bool hasPadding
	{
		get
		{
			return (this.paddingLeft | this.paddingRight | this.paddingTop | this.paddingBottom) != 0;
		}
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x0005AA41 File Offset: 0x00058C41
	public void SetRect(int x, int y, int width, int height)
	{
		this.x = x;
		this.y = y;
		this.width = width;
		this.height = height;
	}

	// Token: 0x06000F76 RID: 3958 RVA: 0x0005AA60 File Offset: 0x00058C60
	public void SetPadding(int left, int bottom, int right, int top)
	{
		this.paddingLeft = left;
		this.paddingBottom = bottom;
		this.paddingRight = right;
		this.paddingTop = top;
	}

	// Token: 0x06000F77 RID: 3959 RVA: 0x0005AA7F File Offset: 0x00058C7F
	public void SetBorder(int left, int bottom, int right, int top)
	{
		this.borderLeft = left;
		this.borderBottom = bottom;
		this.borderRight = right;
		this.borderTop = top;
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x0005AAA0 File Offset: 0x00058CA0
	public void CopyFrom(UISpriteData sd)
	{
		this.name = sd.name;
		this.x = sd.x;
		this.y = sd.y;
		this.width = sd.width;
		this.height = sd.height;
		this.borderLeft = sd.borderLeft;
		this.borderRight = sd.borderRight;
		this.borderTop = sd.borderTop;
		this.borderBottom = sd.borderBottom;
		this.paddingLeft = sd.paddingLeft;
		this.paddingRight = sd.paddingRight;
		this.paddingTop = sd.paddingTop;
		this.paddingBottom = sd.paddingBottom;
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x0005AB49 File Offset: 0x00058D49
	public void CopyBorderFrom(UISpriteData sd)
	{
		this.borderLeft = sd.borderLeft;
		this.borderRight = sd.borderRight;
		this.borderTop = sd.borderTop;
		this.borderBottom = sd.borderBottom;
	}

	// Token: 0x04000B3F RID: 2879
	public string name = "Sprite";

	// Token: 0x04000B40 RID: 2880
	public int x;

	// Token: 0x04000B41 RID: 2881
	public int y;

	// Token: 0x04000B42 RID: 2882
	public int width;

	// Token: 0x04000B43 RID: 2883
	public int height;

	// Token: 0x04000B44 RID: 2884
	public int borderLeft;

	// Token: 0x04000B45 RID: 2885
	public int borderRight;

	// Token: 0x04000B46 RID: 2886
	public int borderTop;

	// Token: 0x04000B47 RID: 2887
	public int borderBottom;

	// Token: 0x04000B48 RID: 2888
	public int paddingLeft;

	// Token: 0x04000B49 RID: 2889
	public int paddingRight;

	// Token: 0x04000B4A RID: 2890
	public int paddingTop;

	// Token: 0x04000B4B RID: 2891
	public int paddingBottom;
}
