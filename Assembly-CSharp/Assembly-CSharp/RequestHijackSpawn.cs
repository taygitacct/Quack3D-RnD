using System;

// Token: 0x02000446 RID: 1094
public class RequestHijackSpawn : Request
{
	// Token: 0x060020C3 RID: 8387 RVA: 0x000C9695 File Offset: 0x000C7895
	public RequestHijackSpawn(int SpawnID, float x, float y, float z, int rotY)
	{
		this.type = 46;
		this.cmd = 3;
		this.SpawnID = SpawnID;
		this.x = x;
		this.y = y;
		this.z = z;
		this.rotY = rotY;
	}

	// Token: 0x04001B75 RID: 7029
	public int SpawnID;

	// Token: 0x04001B76 RID: 7030
	public float x;

	// Token: 0x04001B77 RID: 7031
	public float y;

	// Token: 0x04001B78 RID: 7032
	public float z;

	// Token: 0x04001B79 RID: 7033
	public int rotY;
}
