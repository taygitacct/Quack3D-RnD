using System;

// Token: 0x02000252 RID: 594
internal class RequestLeaderboard : Request
{
	// Token: 0x06001000 RID: 4096 RVA: 0x0005DC14 File Offset: 0x0005BE14
	public RequestLeaderboard()
	{
		this.type = 43;
		this.cmd = 1;
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x0005DC2B File Offset: 0x0005BE2B
	public RequestLeaderboard(int _LeaderboardType)
	{
		this.leaderboardType = _LeaderboardType;
		this.type = 43;
		this.cmd = 1;
	}

	// Token: 0x04000BCD RID: 3021
	public int leaderboardType;
}
