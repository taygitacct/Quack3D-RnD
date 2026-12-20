using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D0 RID: 2000
	public class RequestLeaveGuild : Request
	{
		// Token: 0x06003868 RID: 14440 RVA: 0x00185553 File Offset: 0x00183753
		public RequestLeaveGuild(int memberLeavingID, int guildID)
		{
			this.type = 40;
			this.cmd = 3;
			this.memberIDLeaving = memberLeavingID;
			this.guildID = guildID;
			this.kicker = -1;
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x0018557F File Offset: 0x0018377F
		public RequestLeaveGuild(int memberIDLeaving, int kicker, int guildID)
		{
			this.type = 40;
			this.cmd = 3;
			this.memberIDLeaving = memberIDLeaving;
			this.kicker = kicker;
			this.guildID = guildID;
		}

		// Token: 0x040036CA RID: 14026
		public int memberIDLeaving;

		// Token: 0x040036CB RID: 14027
		public int kicker;

		// Token: 0x040036CC RID: 14028
		public int guildID;
	}
}
