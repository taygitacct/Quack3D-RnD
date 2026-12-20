using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C4 RID: 1988
	public class RequestGuildLevelUp : Request
	{
		// Token: 0x06003853 RID: 14419 RVA: 0x00185319 File Offset: 0x00183519
		public RequestGuildLevelUp(int guildID)
		{
			this.type = 40;
			this.cmd = 11;
			this.guildID = guildID;
		}

		// Token: 0x040036B1 RID: 14001
		public int guildID;
	}
}
