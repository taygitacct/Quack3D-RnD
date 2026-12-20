using System;

// Token: 0x020004A8 RID: 1192
public class ResponseAddSpawn : Response
{
	// Token: 0x0600213D RID: 8509 RVA: 0x000CA560 File Offset: 0x000C8760
	public ResponseAddSpawn(int SpawnID, int PathID, ComVector3 Pos, int RotationY)
	{
		this.type = 46;
		this.cmd = 13;
		this.SpawnID = SpawnID;
		this.PathID = PathID;
		this.Pos = Pos;
		this.RotationY = RotationY;
	}

	// Token: 0x04001CDE RID: 7390
	public int SpawnID;

	// Token: 0x04001CDF RID: 7391
	public int PathID;

	// Token: 0x04001CE0 RID: 7392
	public ComVector3 Pos;

	// Token: 0x04001CE1 RID: 7393
	public int RotationY;
}
