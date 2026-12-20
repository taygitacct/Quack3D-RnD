using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C9 RID: 1993
	public class RequestHouseItemClearAll : Request
	{
		// Token: 0x06003860 RID: 14432 RVA: 0x00185445 File Offset: 0x00183645
		public RequestHouseItemClearAll()
		{
			this.type = 50;
			this.cmd = 4;
		}
	}
}
