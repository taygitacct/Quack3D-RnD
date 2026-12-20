using System;

// Token: 0x020004F5 RID: 1269
public class ResponseHijackSpawn : Response
{
	// Token: 0x060021A6 RID: 8614 RVA: 0x000CB18B File Offset: 0x000C938B
	public ResponseHijackSpawn(int SpawnID, int PathID, ComVector3 Pos, int RotationY)
	{
		this.type = 46;
		this.cmd = 12;
		this.SpawnID = SpawnID;
		this.PathID = PathID;
		this.Pos = Pos;
		this.RotationY = RotationY;
	}

	// Token: 0x04001E18 RID: 7704
	public int SpawnID;

	// Token: 0x04001E19 RID: 7705
	public int PathID;

	// Token: 0x04001E1A RID: 7706
	public ComVector3 Pos;

	// Token: 0x04001E1B RID: 7707
	public int RotationY;

	// Token: 0x04001E1C RID: 7708
	public ComSpawnMeta Meta;

	// Token: 0x04001E1D RID: 7709
	public string NotCarried;
}
