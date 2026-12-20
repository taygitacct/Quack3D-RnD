using System;

// Token: 0x02000546 RID: 1350
public class ResponsePvPDuelChallenge : Response
{
	// Token: 0x06002210 RID: 8720 RVA: 0x000CBC2E File Offset: 0x000C9E2E
	public ResponsePvPDuelChallenge(int challengerId)
	{
		this.type = 20;
		this.cmd = 2;
		this.ChallengerId = challengerId;
	}

	// Token: 0x04001F23 RID: 7971
	public int ChallengerId;
}
