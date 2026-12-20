using System;

// Token: 0x02000479 RID: 1145
public class RequestPvPDuelChallenge : Request
{
	// Token: 0x06002108 RID: 8456 RVA: 0x000C9E33 File Offset: 0x000C8033
	public RequestPvPDuelChallenge(string challengeeName)
	{
		this.type = 20;
		this.cmd = 2;
		this.ChallengeeName = challengeeName;
	}

	// Token: 0x04001BC5 RID: 7109
	public string ChallengeeName;
}
