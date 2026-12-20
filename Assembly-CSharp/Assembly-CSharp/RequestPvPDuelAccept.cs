using System;

// Token: 0x02000478 RID: 1144
public class RequestPvPDuelAccept : Request
{
	// Token: 0x06002107 RID: 8455 RVA: 0x000C9E0E File Offset: 0x000C800E
	public RequestPvPDuelAccept(int challengerId, bool accept)
	{
		this.type = 20;
		this.cmd = 3;
		this.ChallengerId = challengerId;
		this.Accept = accept;
	}

	// Token: 0x04001BC3 RID: 7107
	public int ChallengerId;

	// Token: 0x04001BC4 RID: 7108
	public bool Accept;
}
