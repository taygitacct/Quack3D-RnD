using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000334 RID: 820
public static class Quests
{
	// Token: 0x06001C18 RID: 7192 RVA: 0x000AFD6C File Offset: 0x000ADF6C
	public static void Clear()
	{
		Quests.map = new Dictionary<int, Quest>();
		Quests.qoMap = new Dictionary<int, QuestObjective>();
	}

	// Token: 0x06001C19 RID: 7193 RVA: 0x000AFD84 File Offset: 0x000ADF84
	public static void Add(int id, Quest quest)
	{
		Quest quest2;
		if (Quests.map.TryGetValue(id, out quest2))
		{
			if (quest2 != null || quest == null)
			{
				return;
			}
			Quests.map.Remove(id);
		}
		Quests.map.Add(id, quest);
		if (quest != null)
		{
			foreach (QuestObjective questObjective in quest.Objectives)
			{
				Quests.qoMap[questObjective.ID] = questObjective;
			}
		}
	}

	// Token: 0x06001C1A RID: 7194 RVA: 0x000AFE14 File Offset: 0x000AE014
	public static bool HasKey(int ID)
	{
		return ID <= 0 || Quests.map.ContainsKey(ID);
	}

	// Token: 0x06001C1B RID: 7195 RVA: 0x000AFE27 File Offset: 0x000AE027
	public static Quest Get(int ID)
	{
		if (Quests.map.ContainsKey(ID))
		{
			return Quests.map[ID];
		}
		return null;
	}

	// Token: 0x06001C1C RID: 7196 RVA: 0x000AFE43 File Offset: 0x000AE043
	public static QuestObjective GetObjective(int qoid)
	{
		if (Quests.qoMap.ContainsKey(qoid))
		{
			return Quests.qoMap[qoid];
		}
		return null;
	}

	// Token: 0x06001C1D RID: 7197 RVA: 0x000AFE60 File Offset: 0x000AE060
	public static List<Quest> GetSagaQuests(int sagaID)
	{
		return (from x in Quests.map.Values
		where x != null && x.QSIndex > 0 && x.QSIndex == sagaID && x.IsSagaQuest
		select x).ToList<Quest>();
	}

	// Token: 0x04001539 RID: 5433
	private static Dictionary<int, Quest> map = new Dictionary<int, Quest>();

	// Token: 0x0400153A RID: 5434
	private static Dictionary<int, QuestObjective> qoMap = new Dictionary<int, QuestObjective>();
}
