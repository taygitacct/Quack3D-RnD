using System;
using UnityEngine;

// Token: 0x020006F3 RID: 1779
public class CompositorTaskSkin : CompositorTask
{
	// Token: 0x060033ED RID: 13293 RVA: 0x0016C65F File Offset: 0x0016A85F
	public CompositorTaskSkin(Rectangle rect, Texture2D texBase, Color32 colorA, Color32 colorB)
	{
		this.Rect = rect;
		this.TextureBase = texBase;
		this.ColorA = colorA;
		this.ColorB = colorB;
	}

	// Token: 0x040031AE RID: 12718
	public Color32 ColorA;

	// Token: 0x040031AF RID: 12719
	public Color32 ColorB;
}
