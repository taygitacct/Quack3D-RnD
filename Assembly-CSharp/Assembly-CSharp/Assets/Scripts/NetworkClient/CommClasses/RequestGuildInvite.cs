using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C3 RID: 1987
	public class RequestGuildInvite : Request
	{
		// Token: 0x06003851 RID: 14417 RVA: 0x001852DD File Offset: 0x001834DD
		public RequestGuildInvite()
		{
			this.type = 40;
			this.cmd = 4;
		}

		// Token: 0x06003852 RID: 14418 RVA: 0x001852F4 File Offset: 0x001834F4
		public RequestGuildInvite(int from, string to)
		{
			this.type = 40;
			this.cmd = 4;
			this.FromID = from;
			this.To = to;
		}

		// Token: 0x040036AF RID: 13999
		public int FromID;

		// Token: 0x040036B0 RID: 14000
		public string To;
	}
}
