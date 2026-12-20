using System;

// Token: 0x02000268 RID: 616
public class CTALeaderboard : ClientTriggerAction
{
	// Token: 0x06001064 RID: 4196 RVA: 0x0005FD4C File Offset: 0x0005DF4C
	protected override void OnExecute()
	{
		UILeaderboard.Load(this.leaderboardType);
	}

	// Token: 0x04000C14 RID: 3092
	public int leaderboardType;
}
