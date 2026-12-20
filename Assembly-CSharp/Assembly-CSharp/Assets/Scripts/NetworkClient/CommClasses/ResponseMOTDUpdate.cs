using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007EE RID: 2030
	public class ResponseMOTDUpdate : Response
	{
		// Token: 0x06003893 RID: 14483 RVA: 0x00185805 File Offset: 0x00183A05
		public ResponseMOTDUpdate(string motd, int guildID)
		{
			this.type = 40;
			this.cmd = 10;
			this.motd = motd;
			this.guildID = guildID;
		}

		// Token: 0x04003709 RID: 14089
		public string motd;

		// Token: 0x0400370A RID: 14090
		public int guildID;
	}
}
