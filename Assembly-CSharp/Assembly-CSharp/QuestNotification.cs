using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000608 RID: 1544
public class QuestNotification : MonoBehaviour
{
	// Token: 0x06002705 RID: 9989 RVA: 0x000E6334 File Offset: 0x000E4534
	public void OnEnable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestObjectiveUpdated += this.OnQuestObjectiveUpdated;
			Session.MyPlayerData.QuestAdded += this.OnQuestAccepted;
			Session.MyPlayerData.QuestTurnedIn += this.OnQuestTurnedIn;
		}
	}

	// Token: 0x06002706 RID: 9990 RVA: 0x000E638C File Offset: 0x000E458C
	public void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestObjectiveUpdated -= this.OnQuestObjectiveUpdated;
			Session.MyPlayerData.QuestAdded -= this.OnQuestAccepted;
			Session.MyPlayerData.QuestTurnedIn -= this.OnQuestTurnedIn;
		}
	}

	// Token: 0x06002707 RID: 9991 RVA: 0x000E63E4 File Offset: 0x000E45E4
	public void NotifyAccept(Quest quest)
	{
		if (quest.QSIndex == 43 || quest.QSIndex == 51)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.prefabs[0], base.transform);
		gameObject.transform.parent = base.transform;
		NotificationQuestAccept component = gameObject.GetComponent<NotificationQuestAccept>();
		component.Init(quest);
		this.AddNotification(component);
	}

	// Token: 0x06002708 RID: 9992 RVA: 0x000E6444 File Offset: 0x000E4644
	public void NotifyTurnIn(Quest quest)
	{
		if (quest.QSIndex == 43 || quest.QSIndex == 51)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.prefabs[1], base.transform);
		gameObject.transform.parent = base.transform;
		NotificationQuestTurnIn component = gameObject.GetComponent<NotificationQuestTurnIn>();
		component.Init(quest);
		this.AddNotification(component);
	}

	// Token: 0x06002709 RID: 9993 RVA: 0x000E64A4 File Offset: 0x000E46A4
	public void NotifyComplete(Quest quest)
	{
		if (quest.QSIndex == 43 || quest.QSIndex == 51)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.prefabs[2], base.transform);
		gameObject.transform.parent = base.transform;
		NotificationQuestComplete component = gameObject.GetComponent<NotificationQuestComplete>();
		component.Init(quest);
		this.AddNotification(component);
	}

	// Token: 0x0600270A RID: 9994 RVA: 0x000E6502 File Offset: 0x000E4702
	private void AddNotification(NotificationQuest notification)
	{
		this.notifications.Add(notification);
		if (this.notifications.Count == 1)
		{
			this.notifications[0].Activate();
		}
	}

	// Token: 0x0600270B RID: 9995 RVA: 0x000E652F File Offset: 0x000E472F
	public void RemoveNotification(NotificationQuest notification)
	{
		this.notifications.Remove(notification);
		UnityEngine.Object.Destroy(notification.gameObject);
		if (this.notifications.Count > 0)
		{
			this.notifications[0].Activate();
		}
	}

	// Token: 0x0600270C RID: 9996 RVA: 0x000E6568 File Offset: 0x000E4768
	private void OnQuestObjectiveUpdated(int questID, int qoid)
	{
		QuestObjective objective = Quests.GetObjective(qoid);
		if (Session.MyPlayerData.IsQuestComplete(questID))
		{
			Quest quest = Quests.Get(questID);
			if (quest != null && objective != null && quest.TurnInType != QuestTurnInType.Auto)
			{
				this.NotifyTurnIn(quest);
				return;
			}
		}
		else
		{
			Notification.ShowText(string.Concat(new string[]
			{
				objective.Desc,
				" - ",
				Session.MyPlayerData.GetQuestObjectiveProgress(objective).ToString(),
				"/",
				objective.Qty.ToString()
			}), 3f);
			Chat.Notify(string.Concat(new string[]
			{
				"Quest Objective: ",
				objective.Desc,
				" - ",
				Session.MyPlayerData.GetQuestObjectiveProgress(objective).ToString(),
				"/",
				objective.Qty.ToString()
			}), "[FFB71C]", Chat.FilterType.Notification);
		}
	}

	// Token: 0x0600270D RID: 9997 RVA: 0x000E6660 File Offset: 0x000E4860
	private void OnQuestAccepted(int questID)
	{
		Quest quest = Quests.Get(questID);
		Chat.Notify("Quest Accepted: " + quest.DisplayName, "[FFB71C]", Chat.FilterType.Notification);
		if (quest != null)
		{
			this.NotifyAccept(quest);
		}
	}

	// Token: 0x0600270E RID: 9998 RVA: 0x000E669C File Offset: 0x000E489C
	private void OnQuestTurnedIn(int questID)
	{
		Quest quest = Quests.Get(questID);
		Chat.Notify("Quest Completed: " + quest.DisplayName, "[FFB71C]", Chat.FilterType.Notification);
		if (quest != null)
		{
			this.NotifyComplete(quest);
		}
	}

	// Token: 0x040024E8 RID: 9448
	public List<GameObject> prefabs;

	// Token: 0x040024E9 RID: 9449
	private List<NotificationQuest> notifications = new List<NotificationQuest>();
}
