using System;
using UnityEngine;

// Token: 0x020006F5 RID: 1781
public class CompositorTaskDiffuse : CompositorTask
{
	// Token: 0x060033EF RID: 13295 RVA: 0x0016C6D0 File Offset: 0x0016A8D0
	public CompositorTaskDiffuse(Rectangle rect, Texture2D texCM, Texture2D texBase, bool isRaw)
	{
		this.Rect = rect;
		this.TextureBase = texBase;
		this.TextureCM = texCM;
		this.IsRawGrayscale = isRaw;
	}

	// Token: 0x040031B3 RID: 12723
	public Texture2D TextureCM;
}
