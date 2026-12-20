using System;
using Assets.Scripts.Housing;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007CC RID: 1996
	public class RequestHouseJoin : Request
	{
		// Token: 0x06003863 RID: 14435 RVA: 0x00185498 File Offset: 0x00183698
		public RequestHouseJoin(HouseData houseData)
		{
			this.type = 50;
			this.cmd = 5;
			this.HouseData = houseData;
		}

		// Token: 0x040036C1 RID: 14017
		public HouseData HouseData;
	}
}
