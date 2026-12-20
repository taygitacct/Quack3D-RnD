using System;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007BC RID: 1980
	public class ComHouseBuildData
	{
		// Token: 0x0400368B RID: 13963
		public int HouseID;

		// Token: 0x0400368C RID: 13964
		public Dictionary<int, int> HouseItemCounts = new Dictionary<int, int>();

		// Token: 0x0400368D RID: 13965
		public List<InventoryItem> BuildInventory = new List<InventoryItem>();
	}
}
