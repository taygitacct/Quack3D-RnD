using System;

// Token: 0x02000086 RID: 134
public class IAQuestObjectiveRequiredCore : IARequiredCore
{
	// Token: 0x060002D2 RID: 722 RVA: 0x0001147C File Offset: 0x0000F67C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && myPlayerData.IsQuestObjectiveInProgress(this.QuestID, this.QOID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x000114BB File Offset: 0x0000F6BB
	public IAQuestObjectiveRequiredCore()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x000114EF File Offset: 0x0000F6EF
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x000114F8 File Offset: 0x0000F6F8
	~IAQuestObjectiveRequiredCore()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000246 RID: 582
	public int QuestID;

	// Token: 0x04000247 RID: 583
	public int QOID;

	// Token: 0x04000248 RID: 584
	public bool Not;
}
