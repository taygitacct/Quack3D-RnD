using System;

// Token: 0x02000427 RID: 1063
public class RequestDeleteNPC : Request
{
	// Token: 0x0600209B RID: 8347 RVA: 0x000C920E File Offset: 0x000C740E
	public RequestDeleteNPC(int SpawnListNpcID, int SpawnID)
	{
		this.type = 46;
		this.cmd = 7;
		this.SpawnListNpcID = SpawnListNpcID;
		this.SpawnID = SpawnID;
	}

	// Token: 0x04001B28 RID: 6952
	public int SpawnListNpcID;

	// Token: 0x04001B29 RID: 6953
	public int SpawnID;
}
