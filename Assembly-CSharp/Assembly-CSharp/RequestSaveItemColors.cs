using System;

// Token: 0x0200048C RID: 1164
public class RequestSaveItemColors : Request
{
	// Token: 0x0600211B RID: 8475 RVA: 0x000CA02E File Offset: 0x000C822E
	public RequestSaveItemColors()
	{
		this.type = 46;
		this.cmd = 65;
	}

	// Token: 0x04001C5A RID: 7258
	public int ItemID;

	// Token: 0x04001C5B RID: 7259
	public string ColorR;

	// Token: 0x04001C5C RID: 7260
	public string ColorG;

	// Token: 0x04001C5D RID: 7261
	public string ColorB;

	// Token: 0x04001C5E RID: 7262
	public byte ColorType;

	// Token: 0x04001C5F RID: 7263
	public bool AsNew;

	// Token: 0x04001C60 RID: 7264
	public string NewName;

	// Token: 0x04001C61 RID: 7265
	public string Rename;

	// Token: 0x04001C62 RID: 7266
	public bool NoEquip;

	// Token: 0x04001C63 RID: 7267
	public byte? Mesh0;

	// Token: 0x04001C64 RID: 7268
	public byte? Mesh1;

	// Token: 0x04001C65 RID: 7269
	public byte? MeshF0;

	// Token: 0x04001C66 RID: 7270
	public byte? MeshF1;

	// Token: 0x04001C67 RID: 7271
	public byte? RegionType;

	// Token: 0x04001C68 RID: 7272
	public bool? IsRaw;

	// Token: 0x04001C69 RID: 7273
	public byte? BlendModeR;

	// Token: 0x04001C6A RID: 7274
	public byte? BlendModeG;

	// Token: 0x04001C6B RID: 7275
	public byte? BlendModeB;

	// Token: 0x04001C6C RID: 7276
	public int? AssetBundleID;

	// Token: 0x04001C6D RID: 7277
	public string AssetName;

	// Token: 0x04001C6E RID: 7278
	public string FileCM;

	// Token: 0x04001C6F RID: 7279
	public string FileD;

	// Token: 0x04001C70 RID: 7280
	public string FileC;
}
