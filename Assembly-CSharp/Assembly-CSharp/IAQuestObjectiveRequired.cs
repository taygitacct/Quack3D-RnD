using System;
using UnityEngine;

// Token: 0x02000116 RID: 278
[AddComponentMenu("Interactivity/Requirements/IA Quest Required")]
public class IAQuestObjectiveRequired : InteractionRequirement
{
	// Token: 0x0600049D RID: 1181 RVA: 0x000164F4 File Offset: 0x000146F4
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && myPlayerData.IsQuestObjectiveInProgress(this.QuestID, this.QOID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x00016533 File Offset: 0x00014733
	public void OnEnable()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x00016561 File Offset: 0x00014761
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x00016569 File Offset: 0x00014769
	public void OnDisable()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000385 RID: 901
	public int QuestID;

	// Token: 0x04000386 RID: 902
	public int QOID;

	// Token: 0x04000387 RID: 903
	public bool Not;
}
