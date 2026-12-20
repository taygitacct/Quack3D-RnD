using System;
using UnityEngine;

// Token: 0x020006CB RID: 1739
public class UIQuestTrackerContainer : MonoBehaviour
{
	// Token: 0x06003284 RID: 12932 RVA: 0x00164438 File Offset: 0x00162638
	public void OnEnable()
	{
		Session.MyPlayerData.CurrentlyTrackedQuestUpdated += this.OnTrackedQuestUpdated;
		Session.MyPlayerData.AvailableQuestUpdated += this.OnAvailableQuestUpdated;
		Entities.Instance.me.PvpStateCheck += this.OnPvpStateCheck;
		this.QuestOfferer.Init();
		this.QuestTracker.ShowQuest(Session.MyPlayerData.CurrentlyTrackedQuest);
		this.QuestOfferer.ShowQuest(Session.MyPlayerData.AvailableQuest);
	}

	// Token: 0x06003285 RID: 12933 RVA: 0x001644C4 File Offset: 0x001626C4
	public void OnDisable()
	{
		Session.MyPlayerData.CurrentlyTrackedQuestUpdated -= this.OnTrackedQuestUpdated;
		Session.MyPlayerData.AvailableQuestUpdated -= this.OnAvailableQuestUpdated;
		Entities.Instance.me.PvpStateCheck -= this.OnPvpStateCheck;
	}

	// Token: 0x06003286 RID: 12934 RVA: 0x00164518 File Offset: 0x00162718
	public void OnTrackedQuestUpdated(Quest quest)
	{
		this.QuestTracker.ShowQuest(Session.MyPlayerData.CurrentlyTrackedQuest);
		this.Grid.Reposition();
	}

	// Token: 0x06003287 RID: 12935 RVA: 0x0016453A File Offset: 0x0016273A
	public void OnAvailableQuestUpdated(Quest quest)
	{
		this.QuestOfferer.ShowQuest(Session.MyPlayerData.AvailableQuest);
		this.Grid.Reposition();
	}

	// Token: 0x06003288 RID: 12936 RVA: 0x0016455C File Offset: 0x0016275C
	private void OnPvpStateCheck()
	{
		GameObject gameObject = this.Grid.gameObject;
		AreaData areaData = Game.Instance.AreaData;
		gameObject.SetActive(areaData != null && !areaData.HasPvp);
	}

	// Token: 0x04003080 RID: 12416
	public UIQuestTracker QuestTracker;

	// Token: 0x04003081 RID: 12417
	public UIQuestOfferer QuestOfferer;

	// Token: 0x04003082 RID: 12418
	public UIGrid Grid;
}
