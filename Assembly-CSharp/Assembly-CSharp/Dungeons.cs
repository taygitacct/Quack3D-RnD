using System;
using System.Collections.Generic;

// Token: 0x020002EF RID: 751
public static class Dungeons
{
	// Token: 0x060016A8 RID: 5800 RVA: 0x0008D237 File Offset: 0x0008B437
	public static DungeonData Get(int ID)
	{
		if (Dungeons.map.ContainsKey(ID))
		{
			return Dungeons.map[ID];
		}
		return null;
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x0008D254 File Offset: 0x0008B454
	public static List<DungeonData> GetList(List<int> ids)
	{
		List<DungeonData> list = new List<DungeonData>();
		foreach (int id in ids)
		{
			DungeonData dungeonData = Dungeons.Get(id);
			if (dungeonData != null)
			{
				list.Add(dungeonData);
			}
		}
		return list;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x0008D2B4 File Offset: 0x0008B4B4
	public static void Add(DungeonData dd)
	{
		if (!Dungeons.map.ContainsKey(dd.map.ID))
		{
			Dungeons.map.Add(dd.map.ID, dd);
		}
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x0008D2E3 File Offset: 0x0008B4E3
	public static void Clear()
	{
		Dungeons.map.Clear();
	}

	// Token: 0x0400113F RID: 4415
	private static Dictionary<int, DungeonData> map = new Dictionary<int, DungeonData>();
}
