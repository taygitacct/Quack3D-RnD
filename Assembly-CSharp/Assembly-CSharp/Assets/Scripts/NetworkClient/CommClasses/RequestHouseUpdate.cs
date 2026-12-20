using System;
using Assets.Scripts.Housing;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007CE RID: 1998
	public class RequestHouseUpdate : Request
	{
		// Token: 0x06003865 RID: 14437 RVA: 0x001854D5 File Offset: 0x001836D5
		public RequestHouseUpdate(HouseData houseData)
		{
			this.type = 50;
			this.cmd = 10;
			this.HouseData = houseData;
		}

		// Token: 0x040036C3 RID: 14019
		public HouseData HouseData;
	}
}
