using System;

// Token: 0x02000428 RID: 1064
public class RequestDeletePathNPC : Request
{
	// Token: 0x0600209C RID: 8348 RVA: 0x000C9233 File Offset: 0x000C7433
	public RequestDeletePathNPC(int SpawnID, int PathID)
	{
		this.type = 46;
		this.cmd = 10;
		this.SpawnID = SpawnID;
		this.PathID = PathID;
	}

	// Token: 0x04001B2A RID: 6954
	public int SpawnID;

	// Token: 0x04001B2B RID: 6955
	public int PathID;
}
