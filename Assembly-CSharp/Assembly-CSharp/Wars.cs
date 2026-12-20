using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200035D RID: 861
public static class Wars
{
	// Token: 0x1400008D RID: 141
	// (add) Token: 0x06001D25 RID: 7461 RVA: 0x000B6954 File Offset: 0x000B4B54
	// (remove) Token: 0x06001D26 RID: 7462 RVA: 0x000B6988 File Offset: 0x000B4B88
	public static event Action WarsUpdated;

	// Token: 0x170003DE RID: 990
	// (get) Token: 0x06001D27 RID: 7463 RVA: 0x000B69BB File Offset: 0x000B4BBB
	public static List<War> All
	{
		get
		{
			return Wars.map.Values.ToList<War>();
		}
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x000B69D8 File Offset: 0x000B4BD8
	public static void Clear()
	{
		Wars.map = new Dictionary<int, War>();
	}

	// Token: 0x06001D2A RID: 7466 RVA: 0x000B69E4 File Offset: 0x000B4BE4
	public static void Set(List<War> wars)
	{
		if (wars == null)
		{
			Wars.map.Clear();
		}
		else
		{
			foreach (War war in wars)
			{
				int warID = war.WarID;
				if (!Wars.map.ContainsKey(warID))
				{
					Wars.map.Add(warID, war);
				}
				else
				{
					if (!Wars.map[warID].IsWinner && war.IsWinner)
					{
						FancyNotification.ShowText("War has Ended", war.Name + " won the war!");
					}
					Wars.map[warID] = war;
				}
			}
		}
		if (Wars.WarsUpdated != null)
		{
			Wars.WarsUpdated();
		}
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x000B6AB0 File Offset: 0x000B4CB0
	public static bool HasKey(int id)
	{
		return Wars.map.ContainsKey(id);
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x000B6ABD File Offset: 0x000B4CBD
	public static War Get(int id)
	{
		if (Wars.map.ContainsKey(id))
		{
			return Wars.map[id];
		}
		return null;
	}

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x06001D2D RID: 7469 RVA: 0x000B6AD9 File Offset: 0x000B4CD9
	public static bool IsActive
	{
		get
		{
			return Wars.map.Count > 0;
		}
	}

	// Token: 0x04001668 RID: 5736
	private static Dictionary<int, War> map = new Dictionary<int, War>();
}
