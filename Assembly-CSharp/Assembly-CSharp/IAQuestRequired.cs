using System;
using UnityEngine;

// Token: 0x02000117 RID: 279
[AddComponentMenu("Interactivity/Requirements/IA Quest Required")]
public class IAQuestRequired : InteractionRequirement
{
	// Token: 0x060004A2 RID: 1186 RVA: 0x000165A0 File Offset: 0x000147A0
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.HasQuest(this.QuestID) && !myPlayerData.IsQuestComplete(this.QuestID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x000165DC File Offset: 0x000147DC
	public void OnEnable()
	{
		Game.Instance.QuestLoaded += this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated += this.CheckRequirement;
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x0001660A File Offset: 0x0001480A
	private void CheckRequirement()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x00016612 File Offset: 0x00014812
	public void OnDisable()
	{
		Game.Instance.QuestLoaded -= this.CheckRequirement;
		Session.MyPlayerData.QuestStateUpdated -= this.CheckRequirement;
	}

	// Token: 0x04000388 RID: 904
	public int QuestID;

	// Token: 0x04000389 RID: 905
	public bool Not;
}
