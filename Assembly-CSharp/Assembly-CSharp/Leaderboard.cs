using System;
using System.Collections.Generic;

// Token: 0x02000060 RID: 96
public class Leaderboard
{
	// Token: 0x040001CF RID: 463
	public Leaderboard.LeadboardType type;

	// Token: 0x040001D0 RID: 464
	public List<LeaderboardData> data = new List<LeaderboardData>();

	// Token: 0x02000902 RID: 2306
	public enum LeadboardType
	{
		// Token: 0x04003BA6 RID: 15270
		NULL,
		// Token: 0x04003BA7 RID: 15271
		Giftthulu,
		// Token: 0x04003BA8 RID: 15272
		Cr1tikalSpeedrun,
		// Token: 0x04003BA9 RID: 15273
		SeledenMonsterHunter,
		// Token: 0x04003BAA RID: 15274
		MinuteMan,
		// Token: 0x04003BAB RID: 15275
		RingOfDoom
	}
}
