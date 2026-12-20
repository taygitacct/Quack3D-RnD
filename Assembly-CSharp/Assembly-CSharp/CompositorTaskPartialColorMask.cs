using System;
using UnityEngine;

// Token: 0x020006F7 RID: 1783
public class CompositorTaskPartialColorMask : CompositorTask
{
	// Token: 0x060033F1 RID: 13297 RVA: 0x0016C768 File Offset: 0x0016A968
	public CompositorTaskPartialColorMask(Rectangle rect, Texture2D texCM, Texture2D texBase, Texture2D texDiffuse, EntityArmorColor c, int blendModeR, int blendModeG, int blendModeB, bool isRaw, bool blackUntinted = false)
	{
		this.BlackUntinted = blackUntinted;
		this.Rect = rect;
		this.TextureBase = texBase;
		this.TextureCM = texCM;
		this.TextureDiffuse = texDiffuse;
		this.ColorR = c.R;
		this.ColorG = c.G;
		this.ColorB = c.B;
		this.BlendModeR = blendModeR;
		this.BlendModeG = blendModeG;
		this.BlendModeB = blendModeB;
		this.IsRawGrayscale = isRaw;
	}

	// Token: 0x040031BB RID: 12731
	public Texture2D TextureCM;

	// Token: 0x040031BC RID: 12732
	public Texture2D TextureDiffuse;

	// Token: 0x040031BD RID: 12733
	public Color32 ColorR;

	// Token: 0x040031BE RID: 12734
	public Color32 ColorG;

	// Token: 0x040031BF RID: 12735
	public Color32 ColorB;

	// Token: 0x040031C0 RID: 12736
	public int BlendModeR;

	// Token: 0x040031C1 RID: 12737
	public int BlendModeG;

	// Token: 0x040031C2 RID: 12738
	public int BlendModeB;

	// Token: 0x040031C3 RID: 12739
	public bool BlackUntinted;
}
