using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C2 RID: 1986
	public class RequestGuildChangeRole : Request
	{
		// Token: 0x06003850 RID: 14416 RVA: 0x001852A1 File Offset: 0x001834A1
		public RequestGuildChangeRole(int requesterID, int guildMemberID, int guildID, GuildRole newRole, bool swapRole)
		{
			this.type = 40;
			this.cmd = 6;
			this.requesterID = requesterID;
			this.guildID = guildID;
			this.swapRole = swapRole;
			this.guildMemberID = guildMemberID;
			this.newRole = newRole;
		}

		// Token: 0x040036AA RID: 13994
		public int requesterID;

		// Token: 0x040036AB RID: 13995
		public int guildMemberID;

		// Token: 0x040036AC RID: 13996
		public int guildID;

		// Token: 0x040036AD RID: 13997
		public GuildRole newRole;

		// Token: 0x040036AE RID: 13998
		public bool swapRole;
	}
}
