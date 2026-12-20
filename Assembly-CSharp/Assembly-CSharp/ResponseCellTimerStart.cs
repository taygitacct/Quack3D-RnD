using System;

// Token: 0x020004BB RID: 1211
public class ResponseCellTimerStart : Response
{
	// Token: 0x06002154 RID: 8532 RVA: 0x000CA898 File Offset: 0x000C8A98
	public ResponseCellTimerStart(string description, float time)
	{
		this.type = 8;
		this.cmd = 8;
		this.description = description;
		this.time = time;
	}

	// Token: 0x04001D26 RID: 7462
	public string description;

	// Token: 0x04001D27 RID: 7463
	public float time;
}
