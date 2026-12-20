using System;

// Token: 0x0200049C RID: 1180
public class RequestUpdatePathNPC : Request
{
	// Token: 0x0600212D RID: 8493 RVA: 0x000CA32E File Offset: 0x000C852E
	public RequestUpdatePathNPC(int SpawnID, int PathID, ComVector3 Pos, int RotationY)
	{
		this.type = 46;
		this.cmd = 9;
		this.SpawnID = SpawnID;
		this.PathID = PathID;
		this.Pos = Pos;
		this.RotationY = RotationY;
	}

	// Token: 0x04001CBF RID: 7359
	public int SpawnID;

	// Token: 0x04001CC0 RID: 7360
	public int PathID;

	// Token: 0x04001CC1 RID: 7361
	public ComVector3 Pos;

	// Token: 0x04001CC2 RID: 7362
	public int RotationY;
}
