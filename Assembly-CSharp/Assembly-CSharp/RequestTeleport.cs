using System;

// Token: 0x02000495 RID: 1173
public class RequestTeleport : Request
{
	// Token: 0x06002125 RID: 8485 RVA: 0x000CA19D File Offset: 0x000C839D
	public RequestTeleport(float posX, float posY, float posZ, int rotY, float timeStamp)
	{
		this.type = 46;
		this.cmd = 1;
		this.posX = posX;
		this.posY = posY;
		this.posZ = posZ;
		this.rotY = rotY;
		this.timeStamp = timeStamp;
	}

	// Token: 0x04001CA4 RID: 7332
	public float posX;

	// Token: 0x04001CA5 RID: 7333
	public float posY;

	// Token: 0x04001CA6 RID: 7334
	public float posZ;

	// Token: 0x04001CA7 RID: 7335
	public int rotY;

	// Token: 0x04001CA8 RID: 7336
	public float timeStamp;
}
