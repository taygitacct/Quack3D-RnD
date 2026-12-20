using System;

// Token: 0x02000085 RID: 133
public class IAQuestObjectiveCompletedCore : IARequiredCore
{
	// Token: 0x060002CE RID: 718 RVA: 0x000113AC File Offset: 0x0000F5AC
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && myPlayerData.IsQuestObjectiveCompleted(this.QuestID, this.QOID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002CF RID: 719 RVA: 0x000113EB File Offset: 0x0000F5EB
	public IAQuestObjectiveCompletedCore()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x0001141F File Offset: 0x0000F61F
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00011428 File Offset: 0x0000F628
	~IAQuestObjectiveCompletedCore()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000243 RID: 579
	public int QuestID;

	// Token: 0x04000244 RID: 580
	public int QOID;

	// Token: 0x04000245 RID: 581
	public bool Not;
}
