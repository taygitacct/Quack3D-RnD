using System;

namespace AQ3DServer.GameServer.CommClasses
{
	// Token: 0x020007AE RID: 1966
	public class RequestMailItemClaim : Request
	{
		// Token: 0x06003816 RID: 14358 RVA: 0x00184CE0 File Offset: 0x00182EE0
		public RequestMailItemClaim()
		{
			this.type = 51;
			this.cmd = 6;
		}

		// Token: 0x04003656 RID: 13910
		public int MailID;
	}
}
