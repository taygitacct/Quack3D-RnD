using System;
using System.Collections.Generic;

// Token: 0x02000065 RID: 101
public class Badges
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000265 RID: 613 RVA: 0x0000FD90 File Offset: 0x0000DF90
	// (remove) Token: 0x06000266 RID: 614 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
	public static event Action BadgesLoaded;

	// Token: 0x06000268 RID: 616 RVA: 0x0000FE10 File Offset: 0x0000E010
	public static void Init(Dictionary<int, Badge> badges, Dictionary<int, BadgeTitleCategory> categories)
	{
		foreach (Badge badge in badges.Values)
		{
			if (!Badges.map.ContainsKey(badge.ID))
			{
				Badges.map.Add(badge.ID, badge);
			}
		}
		foreach (BadgeTitleCategory badgeTitleCategory in categories.Values)
		{
			if (!Badges.Categories.ContainsKey(badgeTitleCategory.ID))
			{
				Badges.Categories.Add(badgeTitleCategory.ID, badgeTitleCategory);
			}
		}
		Badges.IsLoaded = true;
		Action badgesLoaded = Badges.BadgesLoaded;
		if (badgesLoaded == null)
		{
			return;
		}
		badgesLoaded();
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0000FEF4 File Offset: 0x0000E0F4
	public static void Clear()
	{
		Badges.map = new Dictionary<int, Badge>();
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000FF00 File Offset: 0x0000E100
	public static void Add(Badge badge)
	{
		if (!Badges.map.ContainsKey(badge.ID))
		{
			Badges.map.Add(badge.ID, badge);
		}
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000FF28 File Offset: 0x0000E128
	public static void Add(List<Badge> badges)
	{
		foreach (Badge badge in badges)
		{
			if (!Badges.map.ContainsKey(badge.ID))
			{
				Badges.map.Add(badge.ID, badge);
			}
		}
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000FF94 File Offset: 0x0000E194
	public static bool HasKey(int ID)
	{
		return Badges.map.ContainsKey(ID);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000FFA1 File Offset: 0x0000E1A1
	public static Badge Get(int ID)
	{
		if (Badges.map.ContainsKey(ID))
		{
			return Badges.map[ID];
		}
		return null;
	}

	// Token: 0x040001E1 RID: 481
	public static Dictionary<int, Badge> map = new Dictionary<int, Badge>();

	// Token: 0x040001E2 RID: 482
	public static Dictionary<int, BadgeTitleCategory> Categories = new Dictionary<int, BadgeTitleCategory>();

	// Token: 0x040001E3 RID: 483
	public static bool IsLoaded;
}
