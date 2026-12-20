using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020000DC RID: 220
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Quest Load")]
public class CTAQuestLoadCore : ClientTriggerActionCore
{
	// Token: 0x060003A8 RID: 936 RVA: 0x00013690 File Offset: 0x00011890
	protected override void OnExecute()
	{
		UIQuest.ShowQuests(this.AcceptQuestIDs, this.TurnInQuestIDs);
	}

	// Token: 0x060003A9 RID: 937 RVA: 0x000136A4 File Offset: 0x000118A4
	public bool AreQuestAvailable()
	{
		foreach (int id in this.AcceptQuestIDs.Union(this.TurnInQuestIDs).ToList<int>())
		{
			Quest quest = Quests.Get(id);
			if (quest == null)
			{
				if (!Quests.HasKey(id))
				{
					return true;
				}
			}
			else if (Session.MyPlayerData.IsQuestAvailable(quest) && ((Session.MyPlayerData.IsQuestComplete(quest.ID) && this.TurnInQuestIDs.Contains(quest.ID)) || this.AcceptQuestIDs.Contains(quest.ID)))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000305 RID: 773
	[FormerlySerializedAs("QuestIDs")]
	public List<int> AcceptQuestIDs = new List<int>();

	// Token: 0x04000306 RID: 774
	[FormerlySerializedAs("QuestIDs")]
	public List<int> TurnInQuestIDs = new List<int>();
}
