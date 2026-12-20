using System;

// Token: 0x02000573 RID: 1395
public class ResponseUpdatePosSpawn : Response
{
	// Token: 0x06002246 RID: 8774 RVA: 0x000CC0F2 File Offset: 0x000CA2F2
	public ResponseUpdatePosSpawn(int SpawnID, int PathID, ComVector3 Pos, int RotationY)
	{
		this.type = 46;
		this.cmd = 11;
		this.SpawnID = SpawnID;
		this.PathID = PathID;
		this.Pos = Pos;
		this.RotationY = RotationY;
	}

	// Token: 0x04001F97 RID: 8087
	public int SpawnID;

	// Token: 0x04001F98 RID: 8088
	public int PathID;

	// Token: 0x04001F99 RID: 8089
	public ComVector3 Pos;

	// Token: 0x04001F9A RID: 8090
	public int RotationY;
}
