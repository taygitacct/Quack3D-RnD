using System;
using System.Collections.Generic;
using Assets.Scripts.Housing;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007BE RID: 1982
	public class ComHouseData
	{
		// Token: 0x04003690 RID: 13968
		public List<ComHouseItem> hItems;

		// Token: 0x04003691 RID: 13969
		public Dictionary<int, HouseItemInfo> hItemInfos;

		// Token: 0x04003692 RID: 13970
		public HouseData hData;

		// Token: 0x04003693 RID: 13971
		public ComHouseBuildData BuildData;

		// Token: 0x04003694 RID: 13972
		public Dictionary<int, HouseRole> Roles;
	}
}
