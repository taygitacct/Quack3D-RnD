using System;

// Token: 0x02000476 RID: 1142
public class RequestPingSession : Request
{
	// Token: 0x06002105 RID: 8453 RVA: 0x000C9DD9 File Offset: 0x000C7FD9
	public RequestPingSession(float ping)
	{
		this.sessionPing = ping;
		this.type = 37;
		this.cmd = 2;
	}

	// Token: 0x04001BC2 RID: 7106
	public float sessionPing;
}
