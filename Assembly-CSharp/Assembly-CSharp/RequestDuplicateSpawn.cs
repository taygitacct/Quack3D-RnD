using System;

// Token: 0x0200042D RID: 1069
public class RequestDuplicateSpawn : Request
{
	// Token: 0x060020A1 RID: 8353 RVA: 0x000C9300 File Offset: 0x000C7500
	public RequestDuplicateSpawn()
	{
		this.type = 46;
		this.cmd = 61;
	}

	// Token: 0x060020A2 RID: 8354 RVA: 0x000C9318 File Offset: 0x000C7518
	public RequestDuplicateSpawn(int srcSpawnID, float posX, float posY, float posZ, int rotY) : this()
	{
		this.SrcSpawnID = srcSpawnID;
		this.PosX = posX;
		this.PosY = posY;
		this.PosZ = posZ;
		this.RotY = rotY;
	}

	// Token: 0x04001B32 RID: 6962
	public int SrcSpawnID;

	// Token: 0x04001B33 RID: 6963
	public float PosX;

	// Token: 0x04001B34 RID: 6964
	public float PosY;

	// Token: 0x04001B35 RID: 6965
	public float PosZ;

	// Token: 0x04001B36 RID: 6966
	public int RotY;
}
