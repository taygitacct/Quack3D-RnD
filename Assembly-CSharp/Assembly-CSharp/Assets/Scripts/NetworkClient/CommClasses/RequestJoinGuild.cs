using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007CF RID: 1999
	public class RequestJoinGuild : Request
	{
		// Token: 0x06003866 RID: 14438 RVA: 0x001854F4 File Offset: 0x001836F4
		public RequestJoinGuild(string guildName, string tag)
		{
			this.guildID = -1;
			this.role = 2;
			this.tag = tag;
			this.guildName = guildName;
			this.type = 40;
			this.cmd = 1;
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x00185527 File Offset: 0x00183727
		public RequestJoinGuild(int charID, int guildID, byte role)
		{
			this.charID = charID;
			this.guildID = guildID;
			this.role = role;
			this.type = 40;
			this.cmd = 1;
		}

		// Token: 0x040036C4 RID: 14020
		public int charID;

		// Token: 0x040036C5 RID: 14021
		public int guildID;

		// Token: 0x040036C6 RID: 14022
		public byte role;

		// Token: 0x040036C7 RID: 14023
		public string guildName;

		// Token: 0x040036C8 RID: 14024
		public string tag;

		// Token: 0x040036C9 RID: 14025
		public GuildMember guildMember;
	}
}
