using System;
using Assets.Scripts.Housing;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C5 RID: 1989
	public class RequestHouseAdd : Request
	{
		// Token: 0x06003854 RID: 14420 RVA: 0x00185338 File Offset: 0x00183538
		public RequestHouseAdd(HouseData houseData)
		{
			this.type = 50;
			this.cmd = 9;
			this.HouseData = houseData;
		}

		// Token: 0x040036B2 RID: 14002
		public HouseData HouseData;
	}
}
