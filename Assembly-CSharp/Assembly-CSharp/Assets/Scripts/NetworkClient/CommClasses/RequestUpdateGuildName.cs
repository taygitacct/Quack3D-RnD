using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D4 RID: 2004
	public class RequestUpdateGuildName : Request
	{
		// Token: 0x0600386D RID: 14445 RVA: 0x00185611 File Offset: 0x00183811
		public RequestUpdateGuildName(string newName, int guildID)
		{
			this.type = 40;
			this.cmd = 8;
			this.newName = newName;
			this.guildID = guildID;
		}

		// Token: 0x040036D0 RID: 14032
		public string newName;

		// Token: 0x040036D1 RID: 14033
		public int guildID;
	}
}
