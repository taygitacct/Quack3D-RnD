using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000220 RID: 544
public interface INGUIAtlas
{
	// Token: 0x17000137 RID: 311
	// (get) Token: 0x06000CC5 RID: 3269
	// (set) Token: 0x06000CC6 RID: 3270
	Material spriteMaterial { get; set; }

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06000CC7 RID: 3271
	// (set) Token: 0x06000CC8 RID: 3272
	List<UISpriteData> spriteList { get; set; }

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06000CC9 RID: 3273
	Texture texture { get; }

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06000CCA RID: 3274
	// (set) Token: 0x06000CCB RID: 3275
	float pixelSize { get; set; }

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x06000CCC RID: 3276
	bool premultipliedAlpha { get; }

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x06000CCD RID: 3277
	// (set) Token: 0x06000CCE RID: 3278
	INGUIAtlas replacement { get; set; }

	// Token: 0x06000CCF RID: 3279
	UISpriteData GetSprite(string name);

	// Token: 0x06000CD0 RID: 3280
	BetterList<string> GetListOfSprites();

	// Token: 0x06000CD1 RID: 3281
	BetterList<string> GetListOfSprites(string match);

	// Token: 0x06000CD2 RID: 3282
	bool References(INGUIAtlas atlas);

	// Token: 0x06000CD3 RID: 3283
	void MarkAsChanged();

	// Token: 0x06000CD4 RID: 3284
	void SortAlphabetically();
}
