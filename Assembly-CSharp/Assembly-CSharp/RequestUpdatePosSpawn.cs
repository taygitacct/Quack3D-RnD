using System;

// Token: 0x0200049D RID: 1181
public class RequestUpdatePosSpawn : Request
{
	// Token: 0x0600212E RID: 8494 RVA: 0x000CA363 File Offset: 0x000C8563
	public RequestUpdatePosSpawn(int SpawnID, ComVector3 Pos, int RotationY, int PathID)
	{
		this.type = 46;
		this.cmd = 2;
		this.SpawnID = SpawnID;
		this.Pos = Pos;
		this.RotationY = RotationY;
		this.PathID = PathID;
	}

	// Token: 0x04001CC3 RID: 7363
	public int SpawnID;

	// Token: 0x04001CC4 RID: 7364
	public ComVector3 Pos;

	// Token: 0x04001CC5 RID: 7365
	public int RotationY;

	// Token: 0x04001CC6 RID: 7366
	public int PathID;
}
