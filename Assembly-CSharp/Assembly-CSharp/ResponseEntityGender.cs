using System;

// Token: 0x020004D9 RID: 1241
public class ResponseEntityGender : Response
{
	// Token: 0x06002175 RID: 8565 RVA: 0x000CACDD File Offset: 0x000C8EDD
	public ResponseEntityGender()
	{
		this.type = 17;
		this.cmd = 24;
	}

	// Token: 0x06002176 RID: 8566 RVA: 0x000CACF8 File Offset: 0x000C8EF8
	public ResponseEntityGender(Entity entity)
	{
		this.type = 17;
		this.cmd = 24;
		this.EntityID = entity.ID;
		this.etyp = entity.type;
		this.gender = entity.baseAsset.gender;
	}

	// Token: 0x04001DC4 RID: 7620
	public int EntityID;

	// Token: 0x04001DC5 RID: 7621
	public Entity.Type etyp;

	// Token: 0x04001DC6 RID: 7622
	public string gender;
}
