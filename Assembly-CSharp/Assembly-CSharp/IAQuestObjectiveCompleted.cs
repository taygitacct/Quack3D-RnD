using System;
using UnityEngine;

// Token: 0x02000115 RID: 277
[AddComponentMenu("Interactivity/Requirements/IA Quest Objective Completed")]
public class IAQuestObjectiveCompleted : InteractionRequirement
{
	// Token: 0x06000498 RID: 1176 RVA: 0x00016448 File Offset: 0x00014648
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && myPlayerData.IsQuestObjectiveCompleted(this.QuestID, this.QOID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x00016487 File Offset: 0x00014687
	public void OnEnable()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x000164B5 File Offset: 0x000146B5
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x000164BD File Offset: 0x000146BD
	public void OnDisable()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000382 RID: 898
	public int QuestID;

	// Token: 0x04000383 RID: 899
	public int QOID;

	// Token: 0x04000384 RID: 900
	public bool Not;
}
