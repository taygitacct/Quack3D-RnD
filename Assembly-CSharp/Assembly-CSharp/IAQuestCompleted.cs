using System;
using UnityEngine;

// Token: 0x02000114 RID: 276
[AddComponentMenu("Interactivity/Requirements/IA Quest Completed")]
public class IAQuestCompleted : InteractionRequirement
{
	// Token: 0x06000493 RID: 1171 RVA: 0x000163A0 File Offset: 0x000145A0
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && myPlayerData.IsQuestComplete(this.QuestID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x000163D9 File Offset: 0x000145D9
	public void OnEnable()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x00016407 File Offset: 0x00014607
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x0001640F File Offset: 0x0001460F
	public void OnDisable()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000380 RID: 896
	public int QuestID;

	// Token: 0x04000381 RID: 897
	public bool Not;
}
