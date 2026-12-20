using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D1 RID: 2001
	public class RequestMOTDUpdate : Request
	{
		// Token: 0x0600386A RID: 14442 RVA: 0x001855AB File Offset: 0x001837AB
		public RequestMOTDUpdate(string motd, int guildID)
		{
			this.type = 40;
			this.cmd = 10;
			this.motd = motd;
			this.guildID = guildID;
		}

		// Token: 0x040036CD RID: 14029
		public string motd;

		// Token: 0x040036CE RID: 14030
		public int guildID;
	}
}
