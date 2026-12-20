using System;

// Token: 0x020004B9 RID: 1209
public class ResponseCellTeleport : Response
{
	// Token: 0x06002151 RID: 8529 RVA: 0x000CA81B File Offset: 0x000C8A1B
	public ResponseCellTeleport()
	{
		this.type = 8;
		this.cmd = 4;
	}

	// Token: 0x06002152 RID: 8530 RVA: 0x000CA834 File Offset: 0x000C8A34
	public ResponseCellTeleport(int entityId, Entity.Type entityType, float posX, float posY, float posZ, float rotY)
	{
		this.type = 8;
		this.cmd = 4;
		this.entityId = entityId;
		this.entityType = entityType;
		this.posX = posX;
		this.posY = posY;
		this.posZ = posZ;
		this.rotY = rotY;
	}

	// Token: 0x04001D20 RID: 7456
	public int entityId;

	// Token: 0x04001D21 RID: 7457
	public Entity.Type entityType;

	// Token: 0x04001D22 RID: 7458
	public float posX;

	// Token: 0x04001D23 RID: 7459
	public float posY;

	// Token: 0x04001D24 RID: 7460
	public float posZ;

	// Token: 0x04001D25 RID: 7461
	public float rotY;
}
