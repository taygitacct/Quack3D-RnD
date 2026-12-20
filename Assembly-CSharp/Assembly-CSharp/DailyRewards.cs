using System;
using System.Collections.Generic;

// Token: 0x020002E9 RID: 745
public static class DailyRewards
{
	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06001687 RID: 5767 RVA: 0x0008C270 File Offset: 0x0008A470
	public static int Count
	{
		get
		{
			return DailyRewards.map.Count;
		}
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x06001688 RID: 5768 RVA: 0x0008C27C File Offset: 0x0008A47C
	public static bool IsEmpty
	{
		get
		{
			return DailyRewards.map.Count == 0;
		}
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x0008C297 File Offset: 0x0008A497
	public static void Clear()
	{
		DailyRewards.map.Clear();
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x0008C2A3 File Offset: 0x0008A4A3
	public static void Add(int day, Item item)
	{
		if (!DailyRewards.map.ContainsKey(day))
		{
			DailyRewards.map.Add(day, item);
		}
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x0008C2BE File Offset: 0x0008A4BE
	public static bool HasKey(int day)
	{
		return DailyRewards.map.ContainsKey(day);
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x0008C2CB File Offset: 0x0008A4CB
	public static Item Get(int day)
	{
		if (DailyRewards.map.ContainsKey(day))
		{
			return DailyRewards.map[day];
		}
		return null;
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x0008C2E7 File Offset: 0x0008A4E7
	public static void Init(Dictionary<int, Item> map)
	{
		DailyRewards.map = map;
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x0008C2F0 File Offset: 0x0008A4F0
	public static string GetChestIcon(int day)
	{
		if (!DailyRewards.map.ContainsKey(day))
		{
			return "";
		}
		int id = DailyRewards.map[day].ID;
		if (id <= 1362)
		{
			if (id == 1200)
			{
				return "CommonChestImage";
			}
			if (id == 1362)
			{
				return "RareChestImage";
			}
		}
		else
		{
			if (id == 1363)
			{
				return "EpicChestImage";
			}
			if (id == 14349)
			{
				return "FrostChestImage";
			}
		}
		return "";
	}

	// Token: 0x04001132 RID: 4402
	public static Dictionary<int, Item> map = new Dictionary<int, Item>();
}
