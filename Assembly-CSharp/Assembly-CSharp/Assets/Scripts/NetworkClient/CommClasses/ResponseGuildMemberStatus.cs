using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007E1 RID: 2017
	public class ResponseGuildMemberStatus : Response
	{
		// Token: 0x040036EB RID: 14059
		public int ID;

		// Token: 0x040036EC RID: 14060
		public GuildMember guildMember;

		// Token: 0x040036ED RID: 14061
		public bool isNewPlayer;
	}
}
