using System;

// Token: 0x02000575 RID: 1397
public class ResponseUpdateRequirements : Response
{
	// Token: 0x06002248 RID: 8776 RVA: 0x000CC12F File Offset: 0x000CA32F
	public ResponseUpdateRequirements(int SpawnID, string Requirements)
	{
		this.type = 46;
		this.cmd = 24;
		this.SpawnID = SpawnID;
		this.Requirements = Requirements;
	}

	// Token: 0x04001F9C RID: 8092
	public int SpawnID;

	// Token: 0x04001F9D RID: 8093
	public string Requirements;
}
