using System;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007DC RID: 2012
	public class ResponseEntityLoadBadges : Response
	{
		// Token: 0x06003876 RID: 14454 RVA: 0x001856CF File Offset: 0x001838CF
		public ResponseEntityLoadBadges()
		{
			this.type = 17;
			this.cmd = 18;
		}

		// Token: 0x040036E2 RID: 14050
		public Dictionary<int, Badge> Badges;

		// Token: 0x040036E3 RID: 14051
		public Dictionary<int, BadgeTitleCategory> Categories;
	}
}
