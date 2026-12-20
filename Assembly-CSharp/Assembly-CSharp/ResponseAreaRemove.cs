using System;

// Token: 0x020004B1 RID: 1201
public class ResponseAreaRemove : Response
{
	// Token: 0x06002148 RID: 8520 RVA: 0x000CA683 File Offset: 0x000C8883
	public ResponseAreaRemove(Entity.Type entityType, int entityID)
	{
		this.type = 7;
		this.cmd = 2;
		this.entityType = entityType;
		this.entityID = entityID;
	}

	// Token: 0x04001CEE RID: 7406
	public int areaID;

	// Token: 0x04001CEF RID: 7407
	public int cellID;

	// Token: 0x04001CF0 RID: 7408
	public Entity.Type entityType;

	// Token: 0x04001CF1 RID: 7409
	public int entityID;
}
