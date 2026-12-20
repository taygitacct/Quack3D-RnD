using System;

// Token: 0x02000580 RID: 1408
public class ResponsePlayerLeaderboardScore : Response
{
	// Token: 0x0600226D RID: 8813 RVA: 0x000CD05A File Offset: 0x000CB25A
	public ResponsePlayerLeaderboardScore()
	{
		this.type = 43;
		this.cmd = 2;
	}

	// Token: 0x04001FB8 RID: 8120
	public int leaderboardPos;

	// Token: 0x04001FB9 RID: 8121
	public int score;
}
