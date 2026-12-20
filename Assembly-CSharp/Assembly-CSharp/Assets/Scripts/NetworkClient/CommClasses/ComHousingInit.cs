using System;
using System.Collections.Generic;
using Assets.Scripts.Housing;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C0 RID: 1984
	public class ComHousingInit
	{
		// Token: 0x04003698 RID: 13976
		public Dictionary<int, HouseData> PersonalHouseData = new Dictionary<int, HouseData>();

		// Token: 0x04003699 RID: 13977
		public Dictionary<int, HouseData> PublicHouseData = new Dictionary<int, HouseData>();

		// Token: 0x0400369A RID: 13978
		public Dictionary<int, Dictionary<int, HouseRole>> Roles = new Dictionary<int, Dictionary<int, HouseRole>>();

		// Token: 0x0400369B RID: 13979
		public List<int> Likes = new List<int>();

		// Token: 0x0400369C RID: 13980
		public int PublicHouseDataCount;

		// Token: 0x0400369D RID: 13981
		public int HouseItemUpgradeLimit;

		// Token: 0x0400369E RID: 13982
		public int HouseItemsPerUpgrade;

		// Token: 0x0400369F RID: 13983
		public int HouseItemUpgradeGuardianBonus;

		// Token: 0x040036A0 RID: 13984
		public int HouseItemUpgradeCost;

		// Token: 0x040036A1 RID: 13985
		public int HouseItemMaxPerSlot;

		// Token: 0x040036A2 RID: 13986
		public int HouseSlotCost;

		// Token: 0x040036A3 RID: 13987
		public int HouseSlotMax;

		// Token: 0x040036A4 RID: 13988
		public int HouseMaxPlayers;

		// Token: 0x040036A5 RID: 13989
		public int HouseMaxRoles;
	}
}
