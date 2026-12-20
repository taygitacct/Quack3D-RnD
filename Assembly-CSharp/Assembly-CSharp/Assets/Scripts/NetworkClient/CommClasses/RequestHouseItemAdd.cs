using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C8 RID: 1992
	public class RequestHouseItemAdd : Request
	{
		// Token: 0x0600385F RID: 14431 RVA: 0x00185427 File Offset: 0x00183627
		public RequestHouseItemAdd(ComHouseItem chItem)
		{
			this.type = 50;
			this.cmd = 1;
			this.RequestedHouseItem = chItem;
		}

		// Token: 0x040036BE RID: 14014
		public ComHouseItem RequestedHouseItem;
	}
}
