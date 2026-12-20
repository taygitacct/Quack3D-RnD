using System;

// Token: 0x02000571 RID: 1393
public class ResponseUpdateNPCEvents : Response
{
	// Token: 0x06002244 RID: 8772 RVA: 0x000CC097 File Offset: 0x000CA297
	public ResponseUpdateNPCEvents(int SpawnID, string Events)
	{
		this.type = 46;
		this.cmd = 38;
		this.SpawnID = SpawnID;
		this.Events = Events;
	}

	// Token: 0x04001F91 RID: 8081
	public int SpawnID;

	// Token: 0x04001F92 RID: 8082
	public string Events;
}
