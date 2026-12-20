using System;
using UnityEngine;

// Token: 0x020006F2 RID: 1778
public class CompositorTaskTest : CompositorTask
{
	// Token: 0x060033EB RID: 13291 RVA: 0x0016C5B0 File Offset: 0x0016A7B0
	public CompositorTaskTest(Rectangle rect, Texture2D texBase, Texture2D texDiffuse, int useDiffuse = 1)
	{
		this.Rect = rect;
		this.TextureBase = texBase;
		this.TextureDiffuse = texDiffuse;
		this.useDiffuse = useDiffuse;
	}

	// Token: 0x060033EC RID: 13292 RVA: 0x0016C5E8 File Offset: 0x0016A7E8
	public CompositorTaskTest(Rectangle rect, Texture2D texCM, Texture2D texBase, Texture2D texDiffuse, EntityArmorColor c, int blendMode, int useDiffuse = 1)
	{
		this.Rect = rect;
		this.TextureBase = texBase;
		this.TextureCM = texCM;
		this.TextureDiffuse = texDiffuse;
		this.ColorR = c.R;
		this.ColorG = c.G;
		this.ColorB = c.B;
		this.BlendMode = blendMode;
		this.useDiffuse = useDiffuse;
	}

	// Token: 0x040031A7 RID: 12711
	public Texture2D TextureCM;

	// Token: 0x040031A8 RID: 12712
	public Texture2D TextureDiffuse;

	// Token: 0x040031A9 RID: 12713
	public Color32 ColorR;

	// Token: 0x040031AA RID: 12714
	public Color32 ColorG;

	// Token: 0x040031AB RID: 12715
	public Color32 ColorB = Color.white;

	// Token: 0x040031AC RID: 12716
	public int BlendMode;

	// Token: 0x040031AD RID: 12717
	public int useDiffuse;
}
