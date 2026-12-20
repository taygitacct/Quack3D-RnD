using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D3 RID: 2003
	public class RequestUpdateGuild : Request
	{
		// Token: 0x0600386C RID: 14444 RVA: 0x001855F3 File Offset: 0x001837F3
		public RequestUpdateGuild(int guildID)
		{
			this.type = 40;
			this.cmd = 2;
			this.guildID = guildID;
		}

		// Token: 0x040036CF RID: 14031
		private int guildID;
	}
}
