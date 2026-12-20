using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006F4 RID: 1780
public class CompositorTaskColorTint : CompositorTask
{
	// Token: 0x060033EE RID: 13294 RVA: 0x0016C684 File Offset: 0x0016A884
	public CompositorTaskColorTint(List<Rectangle> rects, List<Texture2D> textures, List<Color32> colors)
	{
		this.Rectangles = rects;
		this.Textures = textures;
		this.Rect = this.Rectangles[0];
		this.TextureBase = this.Textures[0];
		this.Colors = colors;
	}

	// Token: 0x040031B0 RID: 12720
	public List<Rectangle> Rectangles;

	// Token: 0x040031B1 RID: 12721
	public List<Texture2D> Textures;

	// Token: 0x040031B2 RID: 12722
	public List<Color32> Colors;
}
