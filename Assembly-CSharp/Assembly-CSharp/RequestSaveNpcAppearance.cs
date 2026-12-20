using System;
using System.Collections.Generic;

// Token: 0x0200048E RID: 1166
public class RequestSaveNpcAppearance : Request
{
	// Token: 0x0600211D RID: 8477 RVA: 0x000CA09E File Offset: 0x000C829E
	public RequestSaveNpcAppearance()
	{
		this.type = 46;
		this.cmd = 73;
	}

	// Token: 0x04001C76 RID: 7286
	public int NpcID;

	// Token: 0x04001C77 RID: 7287
	public bool AsNew;

	// Token: 0x04001C78 RID: 7288
	public string NewName;

	// Token: 0x04001C79 RID: 7289
	public int SourceNpcID;

	// Token: 0x04001C7A RID: 7290
	public int CopiedFromNpcID;

	// Token: 0x04001C7B RID: 7291
	public string Gender;

	// Token: 0x04001C7C RID: 7292
	public string ColorR;

	// Token: 0x04001C7D RID: 7293
	public string ColorG;

	// Token: 0x04001C7E RID: 7294
	public string ColorB;

	// Token: 0x04001C7F RID: 7295
	public string SkinA;

	// Token: 0x04001C80 RID: 7296
	public string SkinB;

	// Token: 0x04001C81 RID: 7297
	public string Hair;

	// Token: 0x04001C82 RID: 7298
	public string Eye;

	// Token: 0x04001C83 RID: 7299
	public string Lip;

	// Token: 0x04001C84 RID: 7300
	public string Brow;

	// Token: 0x04001C85 RID: 7301
	public int HairStyle;

	// Token: 0x04001C86 RID: 7302
	public int Braid;

	// Token: 0x04001C87 RID: 7303
	public int Stache;

	// Token: 0x04001C88 RID: 7304
	public int Beard;

	// Token: 0x04001C89 RID: 7305
	public int Face;

	// Token: 0x04001C8A RID: 7306
	public float Scale;

	// Token: 0x04001C8B RID: 7307
	public int? AssetBundleID;

	// Token: 0x04001C8C RID: 7308
	public string AssetName;

	// Token: 0x04001C8D RID: 7309
	public List<ComNpcEquipColors> Equips = new List<ComNpcEquipColors>();
}
