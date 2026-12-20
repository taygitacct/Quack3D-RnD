using System;
using UnityEngine;

// Token: 0x020006F6 RID: 1782
public class CompositorTaskColorMask : CompositorTask
{
	// Token: 0x060033F0 RID: 13296 RVA: 0x0016C6F8 File Offset: 0x0016A8F8
	public CompositorTaskColorMask(Rectangle rect, Texture2D texCM, Texture2D texBase, EntityArmorColor c, int blendModeR, int blendModeG, int blendModeB, bool isRaw)
	{
		this.Rect = rect;
		this.TextureBase = texBase;
		this.TextureCM = texCM;
		this.ColorR = c.R;
		this.ColorG = c.G;
		this.ColorB = c.B;
		this.BlendModeR = blendModeR;
		this.BlendModeG = blendModeG;
		this.BlendModeB = blendModeB;
		this.IsRawGrayscale = isRaw;
	}

	// Token: 0x040031B4 RID: 12724
	public Texture2D TextureCM;

	// Token: 0x040031B5 RID: 12725
	public Color32 ColorR;

	// Token: 0x040031B6 RID: 12726
	public Color32 ColorG;

	// Token: 0x040031B7 RID: 12727
	public Color32 ColorB;

	// Token: 0x040031B8 RID: 12728
	public int BlendModeR;

	// Token: 0x040031B9 RID: 12729
	public int BlendModeG;

	// Token: 0x040031BA RID: 12730
	public int BlendModeB;
}
