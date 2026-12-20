using System;
using System.Collections.Generic;
using Assets.Scripts.Housing;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007E6 RID: 2022
	public class ResponseHouseData : Response
	{
		// Token: 0x040036F6 RID: 14070
		public int ListVersion;

		// Token: 0x040036F7 RID: 14071
		public Dictionary<int, HouseData> HouseData;

		// Token: 0x040036F8 RID: 14072
		public HouseDataCategory Category;

		// Token: 0x040036F9 RID: 14073
		public int ServerListCount;

		// Token: 0x040036FA RID: 14074
		public bool IsReversed;

		// Token: 0x040036FB RID: 14075
		public Dictionary<int, Dictionary<int, HouseRole>> Roles;

		// Token: 0x040036FC RID: 14076
		public HashSet<int> Likes = new HashSet<int>();

		// Token: 0x040036FD RID: 14077
		public bool ResetScroll;
	}
}
