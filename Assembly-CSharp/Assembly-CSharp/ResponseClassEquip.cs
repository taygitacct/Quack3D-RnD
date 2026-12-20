using System;

// Token: 0x020004C2 RID: 1218
public class ResponseClassEquip : Response
{
	// Token: 0x0600215B RID: 8539 RVA: 0x000CA919 File Offset: 0x000C8B19
	public ResponseClassEquip()
	{
		this.type = 26;
		this.cmd = 2;
	}

	// Token: 0x0600215C RID: 8540 RVA: 0x000CA930 File Offset: 0x000C8B30
	public ResponseClassEquip(int classID, Entity entity)
	{
		this.type = 26;
		this.cmd = 2;
		this.ClassID = entity.EquippedClassID;
		this.ClassXP = entity.EquippedClassXP;
		this.EntityID = entity.ID;
		this.etyp = entity.type;
	}

	// Token: 0x04001D33 RID: 7475
	public int EntityID;

	// Token: 0x04001D34 RID: 7476
	public Entity.Type etyp;

	// Token: 0x04001D35 RID: 7477
	public int ClassID;

	// Token: 0x04001D36 RID: 7478
	public int ClassXP;
}
