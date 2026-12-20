using System;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007EC RID: 2028
	public class ResponseItemInvReload : Response
	{
		// Token: 0x04003707 RID: 14087
		public Dictionary<int, List<InventoryItem>> InvItems;
	}
}
