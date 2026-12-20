using System;

// Token: 0x02000084 RID: 132
public class IAQuestCompletedCore : IARequiredCore
{
	// Token: 0x060002CA RID: 714 RVA: 0x000112E0 File Offset: 0x0000F4E0
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && myPlayerData.IsQuestComplete(this.QuestID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00011319 File Offset: 0x0000F519
	public IAQuestCompletedCore()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0001134D File Offset: 0x0000F54D
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00011358 File Offset: 0x0000F558
	~IAQuestCompletedCore()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000241 RID: 577
	public int QuestID;

	// Token: 0x04000242 RID: 578
	public bool Not;
}
