using System;
using System.Collections.Generic;

// Token: 0x020002EE RID: 750
public class DungeonData
{
	// Token: 0x0400113D RID: 4413
	public DungeonData.DungeonMap map;

	// Token: 0x0400113E RID: 4414
	public List<Item> items = new List<Item>();

	// Token: 0x02000A9D RID: 2717
	public class DungeonMap
	{
		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06004377 RID: 17271 RVA: 0x001B1CCA File Offset: 0x001AFECA
		public bool IsDynamicScaling
		{
			get
			{
				return (this.IsDungeon && !this.InvertDynamicScaling) || (!this.IsDungeon && this.InvertDynamicScaling);
			}
		}

		// Token: 0x040042B2 RID: 17074
		public int ID;

		// Token: 0x040042B3 RID: 17075
		public string Name;

		// Token: 0x040042B4 RID: 17076
		public string DisplayName;

		// Token: 0x040042B5 RID: 17077
		public string Description;

		// Token: 0x040042B6 RID: 17078
		public int MinLevel;

		// Token: 0x040042B7 RID: 17079
		public int MaxUsers;

		// Token: 0x040042B8 RID: 17080
		public bool bStaff;

		// Token: 0x040042B9 RID: 17081
		public bool bActive;

		// Token: 0x040042BA RID: 17082
		public int upgradeRestriction;

		// Token: 0x040042BB RID: 17083
		public int levelRestriction;

		// Token: 0x040042BC RID: 17084
		public int powerRestriction;

		// Token: 0x040042BD RID: 17085
		public int questRestriction;

		// Token: 0x040042BE RID: 17086
		public int questValue;

		// Token: 0x040042BF RID: 17087
		public string RequirementText;

		// Token: 0x040042C0 RID: 17088
		public bool IsScaling;

		// Token: 0x040042C1 RID: 17089
		public bool IsChallenge;

		// Token: 0x040042C2 RID: 17090
		public bool IsSeasonal;

		// Token: 0x040042C3 RID: 17091
		public bool InvertDynamicScaling;

		// Token: 0x040042C4 RID: 17092
		public bool IsDungeon;
	}
}
