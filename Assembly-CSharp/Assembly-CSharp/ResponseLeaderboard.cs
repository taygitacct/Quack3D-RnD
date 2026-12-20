using System;

// Token: 0x02000257 RID: 599
internal class ResponseLeaderboard : Response
{
	// Token: 0x06001007 RID: 4103 RVA: 0x0005DCC3 File Offset: 0x0005BEC3
	public ResponseLeaderboard()
	{
		this.type = 43;
		this.cmd = 1;
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x0005DCDA File Offset: 0x0005BEDA
	public ResponseLeaderboard(Leaderboard board, int score, int pos)
	{
		this.type = 43;
		this.cmd = 1;
		this.leaderboard = board;
	}

	// Token: 0x04000BD3 RID: 3027
	public Leaderboard leaderboard;

	// Token: 0x04000BD4 RID: 3028
	public int myScore;

	// Token: 0x04000BD5 RID: 3029
	public int myPos;
}
