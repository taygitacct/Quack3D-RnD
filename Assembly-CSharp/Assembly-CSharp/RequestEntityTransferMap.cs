using System;

// Token: 0x02000437 RID: 1079
public class RequestEntityTransferMap : Request
{
	// Token: 0x060020B2 RID: 8370 RVA: 0x000C94C3 File Offset: 0x000C76C3
	public RequestEntityTransferMap()
	{
		this.type = 17;
		this.cmd = 14;
	}

	// Token: 0x060020B3 RID: 8371 RVA: 0x000C94DB File Offset: 0x000C76DB
	public RequestEntityTransferMap(int mapID, int cellID, int spawnID)
	{
		this.type = 17;
		this.cmd = 14;
		this.MapID = mapID;
		this.CellID = cellID;
		this.SpawnID = spawnID;
	}

	// Token: 0x04001B5B RID: 7003
	public int MapID;

	// Token: 0x04001B5C RID: 7004
	public int CellID;

	// Token: 0x04001B5D RID: 7005
	public int SpawnID;
}
