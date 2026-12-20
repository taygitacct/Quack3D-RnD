using System;
using UnityEngine;

// Token: 0x020006F1 RID: 1777
public class CompositorTask
{
	// Token: 0x060033E9 RID: 13289 RVA: 0x0016C592 File Offset: 0x0016A792
	public CompositorTask()
	{
	}

	// Token: 0x060033EA RID: 13290 RVA: 0x0016C59A File Offset: 0x0016A79A
	public CompositorTask(Rectangle rect, Texture2D tex)
	{
		this.Rect = rect;
		this.TextureBase = tex;
	}

	// Token: 0x040031A4 RID: 12708
	public Rectangle Rect;

	// Token: 0x040031A5 RID: 12709
	public Texture2D TextureBase;

	// Token: 0x040031A6 RID: 12710
	public bool IsRawGrayscale;
}
