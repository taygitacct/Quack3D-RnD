using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000222 RID: 546
public interface INGUIFont
{
	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000CE7 RID: 3303
	// (set) Token: 0x06000CE8 RID: 3304
	BMFont bmFont { get; set; }

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000CE9 RID: 3305
	// (set) Token: 0x06000CEA RID: 3306
	int texWidth { get; set; }

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000CEB RID: 3307
	// (set) Token: 0x06000CEC RID: 3308
	int texHeight { get; set; }

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06000CED RID: 3309
	bool hasSymbols { get; }

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06000CEE RID: 3310
	// (set) Token: 0x06000CEF RID: 3311
	List<BMSymbol> symbols { get; set; }

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000CF0 RID: 3312
	// (set) Token: 0x06000CF1 RID: 3313
	INGUIAtlas atlas { get; set; }

	// Token: 0x06000CF2 RID: 3314
	UISpriteData GetSprite(string spriteName);

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06000CF3 RID: 3315
	// (set) Token: 0x06000CF4 RID: 3316
	Material material { get; set; }

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06000CF5 RID: 3317
	bool premultipliedAlphaShader { get; }

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x06000CF6 RID: 3318
	bool packedFontShader { get; }

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000CF7 RID: 3319
	Texture2D texture { get; }

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06000CF8 RID: 3320
	// (set) Token: 0x06000CF9 RID: 3321
	Rect uvRect { get; set; }

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000CFA RID: 3322
	// (set) Token: 0x06000CFB RID: 3323
	string spriteName { get; set; }

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000CFC RID: 3324
	bool isValid { get; }

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000CFD RID: 3325
	// (set) Token: 0x06000CFE RID: 3326
	int defaultSize { get; set; }

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000CFF RID: 3327
	UISpriteData sprite { get; }

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06000D00 RID: 3328
	// (set) Token: 0x06000D01 RID: 3329
	INGUIFont replacement { get; set; }

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000D02 RID: 3330
	INGUIFont finalFont { get; }

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000D03 RID: 3331
	bool isDynamic { get; }

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06000D04 RID: 3332
	// (set) Token: 0x06000D05 RID: 3333
	Font dynamicFont { get; set; }

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x06000D06 RID: 3334
	// (set) Token: 0x06000D07 RID: 3335
	FontStyle dynamicFontStyle { get; set; }

	// Token: 0x06000D08 RID: 3336
	bool References(INGUIFont font);

	// Token: 0x06000D09 RID: 3337
	void MarkAsChanged();

	// Token: 0x06000D0A RID: 3338
	void UpdateUVRect();

	// Token: 0x06000D0B RID: 3339
	BMSymbol MatchSymbol(string text, int offset, int textLength);

	// Token: 0x06000D0C RID: 3340
	void AddSymbol(string sequence, string spriteName);

	// Token: 0x06000D0D RID: 3341
	void RemoveSymbol(string sequence);

	// Token: 0x06000D0E RID: 3342
	void RenameSymbol(string before, string after);

	// Token: 0x06000D0F RID: 3343
	bool UsesSprite(string s);
}
