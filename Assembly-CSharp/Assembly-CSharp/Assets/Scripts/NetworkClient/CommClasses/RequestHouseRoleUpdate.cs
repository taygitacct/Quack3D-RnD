using System;
using Assets.Scripts.Housing;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007CD RID: 1997
	public class RequestHouseRoleUpdate : Request
	{
		// Token: 0x06003864 RID: 14436 RVA: 0x001854B6 File Offset: 0x001836B6
		public RequestHouseRoleUpdate(HouseRole role)
		{
			this.type = 50;
			this.cmd = 19;
			this.Role = role;
		}

		// Token: 0x040036C2 RID: 14018
		public HouseRole Role;
	}
}
