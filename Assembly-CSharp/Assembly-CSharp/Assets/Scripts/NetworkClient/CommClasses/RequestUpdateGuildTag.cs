using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D5 RID: 2005
	public class RequestUpdateGuildTag : Request
	{
		// Token: 0x0600386E RID: 14446 RVA: 0x00185636 File Offset: 0x00183836
		public RequestUpdateGuildTag(string newTag, int guildID)
		{
			this.type = 40;
			this.cmd = 9;
			this.newTag = newTag;
			this.guildID = guildID;
		}

		// Token: 0x040036D2 RID: 14034
		public string newTag;

		// Token: 0x040036D3 RID: 14035
		public int guildID;
	}
}
