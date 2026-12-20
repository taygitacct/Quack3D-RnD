using System;

// Token: 0x02000539 RID: 1337
public class ResponsePartyPrivacy : Response
{
	// Token: 0x060021FC RID: 8700 RVA: 0x000CBA33 File Offset: 0x000C9C33
	public ResponsePartyPrivacy()
	{
		this.type = 31;
		this.cmd = 11;
	}

	// Token: 0x04001F0A RID: 7946
	public bool IsPrivate;
}
