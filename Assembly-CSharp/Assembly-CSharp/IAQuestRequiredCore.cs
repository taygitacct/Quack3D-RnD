using System;

// Token: 0x02000087 RID: 135
public class IAQuestRequiredCore : IARequiredCore
{
	// Token: 0x060002D6 RID: 726 RVA: 0x0001154C File Offset: 0x0000F74C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && !myPlayerData.IsQuestComplete(this.QuestID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00011588 File Offset: 0x0000F788
	public IAQuestRequiredCore()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x000115BC File Offset: 0x0000F7BC
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x000115C4 File Offset: 0x0000F7C4
	~IAQuestRequiredCore()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000249 RID: 585
	public int QuestID;

	// Token: 0x0400024A RID: 586
	public bool Not;
}
