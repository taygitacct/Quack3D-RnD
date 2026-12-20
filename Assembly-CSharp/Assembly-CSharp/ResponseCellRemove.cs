using System;

// Token: 0x020004B8 RID: 1208
public class ResponseCellRemove : Response
{
	// Token: 0x06002150 RID: 8528 RVA: 0x000CA7F7 File Offset: 0x000C89F7
	public ResponseCellRemove(Entity.Type entityType, int entityID)
	{
		this.type = 8;
		this.cmd = 3;
		this.entityType = entityType;
		this.entityID = entityID;
	}

	// Token: 0x04001D1C RID: 7452
	public int areaID;

	// Token: 0x04001D1D RID: 7453
	public int cellID;

	// Token: 0x04001D1E RID: 7454
	public Entity.Type entityType;

	// Token: 0x04001D1F RID: 7455
	public int entityID;
}
