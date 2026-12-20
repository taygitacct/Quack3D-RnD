using System;

// Token: 0x02000572 RID: 1394
public class ResponseUpdatePathNPC : Response
{
	// Token: 0x06002245 RID: 8773 RVA: 0x000CC0BD File Offset: 0x000CA2BD
	public ResponseUpdatePathNPC(int SpawnID, int PathID, ComVector3 Pos, int RotationY)
	{
		this.type = 46;
		this.cmd = 18;
		this.SpawnID = SpawnID;
		this.PathID = PathID;
		this.Pos = Pos;
		this.RotationY = RotationY;
	}

	// Token: 0x04001F93 RID: 8083
	public int SpawnID;

	// Token: 0x04001F94 RID: 8084
	public int PathID;

	// Token: 0x04001F95 RID: 8085
	public ComVector3 Pos;

	// Token: 0x04001F96 RID: 8086
	public int RotationY;
}
