using System;

// Token: 0x020000D5 RID: 213
public class CTALeaderboardCore : ClientTriggerActionCore
{
	// Token: 0x06000396 RID: 918 RVA: 0x0001345A File Offset: 0x0001165A
	protected override void OnExecute()
	{
		UILeaderboard.Load(this.leaderboardType);
	}

	// Token: 0x040002F7 RID: 759
	public int leaderboardType;
}
