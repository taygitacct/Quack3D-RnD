using System;

// Token: 0x020004D8 RID: 1240
public class ResponseEntityCustomize : Response
{
	// Token: 0x06002173 RID: 8563 RVA: 0x000CABDE File Offset: 0x000C8DDE
	public ResponseEntityCustomize()
	{
		this.type = 17;
		this.cmd = 11;
	}

	// Token: 0x06002174 RID: 8564 RVA: 0x000CABF8 File Offset: 0x000C8DF8
	public ResponseEntityCustomize(Entity entity)
	{
		this.type = 17;
		this.cmd = 11;
		this.EntityID = entity.ID;
		this.etyp = entity.type;
		this.HairColor = entity.baseAsset.ColorHair;
		this.SkinColorA = entity.baseAsset.ColorSkinA;
		this.SkinColorB = entity.baseAsset.ColorSkinB;
		this.EyeColor = entity.baseAsset.ColorEye;
		this.LipColor = entity.baseAsset.ColorLip;
		this.BrowColor = entity.baseAsset.ColorBrow;
		this.hair = entity.baseAsset.Hair;
		this.braid = entity.baseAsset.Braid;
		this.stache = entity.baseAsset.Stache;
		this.beard = entity.baseAsset.Beard;
	}

	// Token: 0x04001DB8 RID: 7608
	public int EntityID;

	// Token: 0x04001DB9 RID: 7609
	public Entity.Type etyp;

	// Token: 0x04001DBA RID: 7610
	public string HairColor;

	// Token: 0x04001DBB RID: 7611
	public string SkinColorA;

	// Token: 0x04001DBC RID: 7612
	public string SkinColorB;

	// Token: 0x04001DBD RID: 7613
	public string EyeColor;

	// Token: 0x04001DBE RID: 7614
	public string LipColor;

	// Token: 0x04001DBF RID: 7615
	public string BrowColor;

	// Token: 0x04001DC0 RID: 7616
	public int hair;

	// Token: 0x04001DC1 RID: 7617
	public int braid;

	// Token: 0x04001DC2 RID: 7618
	public int stache;

	// Token: 0x04001DC3 RID: 7619
	public int beard;
}
