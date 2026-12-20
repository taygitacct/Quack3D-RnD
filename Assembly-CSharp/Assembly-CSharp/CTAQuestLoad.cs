using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020000B4 RID: 180
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Quest Load")]
public class CTAQuestLoad : ClientTriggerAction
{
	// Token: 0x06000348 RID: 840 RVA: 0x000126FB File Offset: 0x000108FB
	protected override void OnExecute()
	{
		UIQuest.ShowQuests(this.AcceptQuestIDs, this.TurnInQuestIDs);
	}

	// Token: 0x06000349 RID: 841 RVA: 0x00012710 File Offset: 0x00010910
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

	// Token: 0x0400029E RID: 670
	[FormerlySerializedAs("QuestIDs")]
	public List<int> AcceptQuestIDs = new List<int>();

	// Token: 0x0400029F RID: 671
	[FormerlySerializedAs("QuestIDs")]
	public List<int> TurnInQuestIDs = new List<int>();
}
