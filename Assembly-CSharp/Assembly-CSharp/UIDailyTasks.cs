using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x02000747 RID: 1863
public class UIDailyTasks : UIMenuWindow
{
	// Token: 0x0600358C RID: 13708 RVA: 0x00176D81 File Offset: 0x00174F81
	private void Start()
	{
		Session.MyPlayerData.DailyTaskUpdated += this.UpdateTaskUI;
	}

	// Token: 0x0600358D RID: 13709 RVA: 0x00176D99 File Offset: 0x00174F99
	public static void Toggle()
	{
		if (UIDailyTasks.instance == null)
		{
			UIDailyTasks.Show();
			return;
		}
		UIDailyTasks.instance.Close();
	}

	// Token: 0x0600358E RID: 13710 RVA: 0x00176DB8 File Offset: 0x00174FB8
	public static void Show()
	{
		if (!UIDailyTasks.CheckAccess())
		{
			return;
		}
		if (UIDailyTasks.instance == null)
		{
			UIDailyTasks.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/DailyTaskUI"), UIManager.Instance.transform).GetComponent<UIDailyTasks>();
			UIDailyTasks.instance.Init();
			UIDailyTasks.instance.UpdateTaskUI();
		}
	}

	// Token: 0x0600358F RID: 13711 RVA: 0x00176E14 File Offset: 0x00175014
	private static bool CheckAccess()
	{
		if (Entities.Instance.me.Level < 3)
		{
			MessageBox.Show("Daily Tasks", "Daily Tasks are available starting at Level " + 3.ToString() + "!", null);
			return false;
		}
		return true;
	}

	// Token: 0x06003590 RID: 13712 RVA: 0x00176E59 File Offset: 0x00175059
	protected override void Init()
	{
		this.fakeTasks = ArtixRandom.Range(1, 1000);
		if (this.fakeTasks > 999)
		{
			this.TaskHeader.GetComponent<UILabel>().text = "Fake Tasks";
		}
		base.Init();
	}

	// Token: 0x06003591 RID: 13713 RVA: 0x00176E94 File Offset: 0x00175094
	private void UpdateTaskUI()
	{
		if (this.TaskListItemTemplate == null)
		{
			return;
		}
		this.TaskListItemTemplate.SetActive(true);
		int i = 1;
		int childCount = this.RankTable.transform.childCount;
		while (i < childCount)
		{
			this.RankTable.transform.GetChild(i).gameObject.SetActive(false);
			UnityEngine.Object.Destroy(this.RankTable.transform.GetChild(i).gameObject);
			i++;
		}
		if (Session.MyPlayerData.serverDailyTasks[0] == null)
		{
			return;
		}
		List<CharDailyTask> list = (from x in Session.MyPlayerData.charDailyTasks
		orderby x.taskID
		select x).ToList<CharDailyTask>();
		List<DailyTask> list2 = (from x in Session.MyPlayerData.serverDailyTasks
		orderby x.taskID
		select x).ToList<DailyTask>();
		List<CombinedDailyTask> list3 = new List<CombinedDailyTask>();
		for (int j = 0; j < list.Count; j++)
		{
			int xp = (int)Math.Ceiling((double)((float)Levels.GetXPToLevel(Entities.Instance.me.Level, Session.MyPlayerData.LevelCap) * list2[j].xpRewardMultiplier * Session.MyPlayerData.DailyTaskMultiplier));
			int gold = (int)Math.Ceiling((double)((float)Gold.GetBaseQuestGold(Entities.Instance.me.Level) * list2[j].goldRewardMultiplier));
			CombinedDailyTask item = new CombinedDailyTask(list[j].taskID, list[j].curQty, list2[j].targetQty, list2[j].desc, xp, gold, list[j].collected, list2[j].visible, list2[j].category, list2[j].metaTask);
			if (list2[j].metaTask)
			{
				this.metaDaily = item;
			}
			else if (list2[j].visible)
			{
				list3.Add(item);
			}
		}
		list3 = (from x in list3
		orderby x.completionPercent descending, x.collected
		select x).ToList<CombinedDailyTask>();
		this.TaskListItemTemplate.transform.GetChild(0).GetComponent<UILabel>().text = "";
		this.TaskXPRewardLabel.text = (list3[0].xpReward.ToString() ?? "");
		this.TaskGoldRewardLabel.text = (list3[0].goldReward.ToString() ?? "");
		foreach (CombinedDailyTask combinedDailyTask in list3)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.TaskListItemTemplate, this.RankTable.transform);
			gameObject.transform.GetChild(2).GetComponent<DailyTaskButtonData>().task = combinedDailyTask;
			gameObject.transform.GetChild(0).GetComponent<UILabel>().text = combinedDailyTask.desc;
			gameObject.transform.GetChild(1).GetChild(5).GetComponent<UILabel>().text = (combinedDailyTask.xpReward.ToString() ?? "");
			gameObject.transform.GetChild(1).GetChild(6).GetComponent<UILabel>().text = (combinedDailyTask.goldReward.ToString() ?? "");
			if (combinedDailyTask.completed && combinedDailyTask.collected)
			{
				gameObject.transform.GetChild(1).GetChild(1).GetComponent<UISprite>().color = this.completedColors[0];
				gameObject.transform.GetChild(2).GetComponent<UIButton>().isEnabled = false;
				gameObject.transform.GetChild(2).GetChild(0).gameObject.SetActive(false);
				gameObject.transform.GetChild(1).GetChild(3).GetComponent<UILabel>().text = "COMPLETE";
				gameObject.transform.GetChild(6).gameObject.SetActive(true);
				gameObject.transform.GetChild(6).gameObject.GetComponent<UISprite>().color = this.completedColors[2];
				gameObject.transform.GetChild(7).gameObject.SetActive(false);
				gameObject.transform.GetChild(1).GetChild(5).gameObject.SetActive(false);
				gameObject.transform.GetChild(1).GetChild(6).gameObject.SetActive(false);
				gameObject.transform.GetChild(8).gameObject.SetActive(false);
				gameObject.transform.GetChild(9).gameObject.SetActive(false);
			}
			else if (combinedDailyTask.completed)
			{
				gameObject.transform.GetChild(1).GetChild(1).GetComponent<UISprite>().color = this.completedColors[0];
				gameObject.transform.GetChild(1).GetChild(3).GetComponent<UILabel>().text = string.Concat(new string[]
				{
					"(",
					combinedDailyTask.curQty.ToString(),
					"/",
					combinedDailyTask.targetQty.ToString(),
					")"
				});
				gameObject.transform.GetChild(2).GetComponent<UIButton>().isEnabled = true;
				gameObject.transform.GetChild(2).GetChild(0).gameObject.SetActive(true);
				gameObject.transform.GetChild(6).gameObject.SetActive(true);
				gameObject.transform.GetChild(6).gameObject.GetComponent<UISprite>().color = this.completedColors[1];
				gameObject.transform.GetChild(7).gameObject.SetActive(true);
			}
			else
			{
				gameObject.transform.GetChild(1).GetChild(3).GetComponent<UILabel>().text = string.Concat(new string[]
				{
					"(",
					combinedDailyTask.curQty.ToString(),
					"/",
					combinedDailyTask.targetQty.ToString(),
					")"
				});
				gameObject.transform.GetChild(2).GetComponent<UIButton>().isEnabled = false;
				gameObject.transform.GetChild(2).GetChild(0).gameObject.SetActive(false);
				gameObject.transform.GetChild(5).gameObject.SetActive(false);
				gameObject.transform.GetChild(6).gameObject.SetActive(false);
				gameObject.transform.GetChild(7).gameObject.SetActive(false);
			}
			if (!combinedDailyTask.collected)
			{
				gameObject.transform.GetChild(1).GetComponent<UISlider>().value = combinedDailyTask.completionPercent;
			}
			else
			{
				gameObject.transform.GetChild(1).GetComponent<UISlider>().value = 1f;
			}
		}
		if (!this.metaDaily.collected)
		{
			this.MetaTaskBar.value = this.metaDaily.completionPercent;
		}
		else
		{
			this.MetaTaskBar.value = 1f;
		}
		this.fillDetails(this.MetaTask, this.metaDaily);
		this.TaskListItemTemplate.SetActive(false);
		this.RankTable.Reposition();
	}

	// Token: 0x06003592 RID: 13714 RVA: 0x001776A0 File Offset: 0x001758A0
	private void fillDetails(GameObject taskTemplateUI, CombinedDailyTask combinedDaily)
	{
		taskTemplateUI.transform.GetChild(2).GetComponent<DailyTaskButtonData>().task = combinedDaily;
		taskTemplateUI.transform.GetChild(0).GetComponent<UILabel>().text = combinedDaily.desc;
		if (Entities.Instance.me.Level == Session.MyPlayerData.EndGame)
		{
			Item item = Items.Get(Session.MyPlayerData.InertRuneItemID);
			this.EndGameMetaDisplay.SetActive(true);
			this.NonEndGameMetaDisplay.SetActive(false);
			this.EndGameRuneIcon.spriteName = item.Icon;
			this.EndGameRuneRewardLabel.text = item.Name + " x" + Session.MyPlayerData.InertRunesPerDaily.ToString();
			this.EndGameXPLabel.text = (combinedDaily.xpReward.ToString() ?? "");
			this.EndGamegoldLabel.text = (combinedDaily.goldReward.ToString() ?? "");
		}
		else
		{
			this.EndGameMetaDisplay.SetActive(false);
			this.NonEndGameMetaDisplay.SetActive(true);
			this.NonEndGameMetaXpRewardLabel.text = (combinedDaily.xpReward.ToString() ?? "");
			this.NonEndGameMetaGoldRewardLabel.text = (combinedDaily.goldReward.ToString() ?? "");
		}
		if (combinedDaily.completed && combinedDaily.collected)
		{
			taskTemplateUI.transform.GetChild(6).GetComponent<UISprite>().color = this.completedColors[0];
			taskTemplateUI.transform.GetChild(2).GetComponent<UIButton>().isEnabled = false;
			taskTemplateUI.transform.GetChild(2).GetChild(0).gameObject.SetActive(false);
			taskTemplateUI.transform.GetChild(1).GetChild(3).GetComponent<UILabel>().text = "COMPLETE!";
			taskTemplateUI.transform.GetChild(6).gameObject.SetActive(true);
			taskTemplateUI.transform.GetChild(6).gameObject.GetComponent<UISprite>().color = this.completedColors[2];
			taskTemplateUI.transform.GetChild(7).gameObject.SetActive(false);
			return;
		}
		if (combinedDaily.completed)
		{
			taskTemplateUI.transform.GetChild(6).GetComponent<UISprite>().color = this.completedColors[0];
			taskTemplateUI.transform.GetChild(1).GetChild(3).GetComponent<UILabel>().text = combinedDaily.curQty.ToString() + "/" + combinedDaily.targetQty.ToString();
			taskTemplateUI.transform.GetChild(2).GetComponent<UIButton>().isEnabled = true;
			taskTemplateUI.transform.GetChild(2).GetChild(0).gameObject.SetActive(true);
			taskTemplateUI.transform.GetChild(6).gameObject.SetActive(true);
			taskTemplateUI.transform.GetChild(6).gameObject.GetComponent<UISprite>().color = this.completedColors[1];
			taskTemplateUI.transform.GetChild(7).gameObject.SetActive(true);
			return;
		}
		taskTemplateUI.transform.GetChild(1).GetChild(3).GetComponent<UILabel>().text = combinedDaily.curQty.ToString() + "/" + combinedDaily.targetQty.ToString();
		taskTemplateUI.transform.GetChild(2).GetComponent<UIButton>().isEnabled = false;
		taskTemplateUI.transform.GetChild(2).GetChild(0).gameObject.SetActive(false);
		taskTemplateUI.transform.GetChild(6).gameObject.SetActive(false);
		taskTemplateUI.transform.GetChild(7).gameObject.SetActive(false);
	}

	// Token: 0x04003359 RID: 13145
	private const int Level_Restriction = 3;

	// Token: 0x0400335A RID: 13146
	private static UIDailyTasks instance;

	// Token: 0x0400335B RID: 13147
	public GameObject TaskListItemTemplate;

	// Token: 0x0400335C RID: 13148
	public GameObject MetaTask;

	// Token: 0x0400335D RID: 13149
	public GameObject NonEndGameMetaDisplay;

	// Token: 0x0400335E RID: 13150
	public GameObject TaskHeader;

	// Token: 0x0400335F RID: 13151
	public GameObject EndGameMetaDisplay;

	// Token: 0x04003360 RID: 13152
	public UILabel TaskXPRewardLabel;

	// Token: 0x04003361 RID: 13153
	public UILabel TaskGoldRewardLabel;

	// Token: 0x04003362 RID: 13154
	public UILabel NonEndGameMetaXpRewardLabel;

	// Token: 0x04003363 RID: 13155
	public UILabel NonEndGameMetaGoldRewardLabel;

	// Token: 0x04003364 RID: 13156
	public UISlider MetaTaskBar;

	// Token: 0x04003365 RID: 13157
	public UILabel EndGameXPLabel;

	// Token: 0x04003366 RID: 13158
	public UILabel EndGamegoldLabel;

	// Token: 0x04003367 RID: 13159
	public UILabel EndGameRuneRewardLabel;

	// Token: 0x04003368 RID: 13160
	public UISprite EndGameRuneIcon;

	// Token: 0x04003369 RID: 13161
	public UIGrid RankTable;

	// Token: 0x0400336A RID: 13162
	public Color[] completedColors;

	// Token: 0x0400336B RID: 13163
	public CombinedDailyTask metaDaily;

	// Token: 0x0400336C RID: 13164
	public int fakeTasks;
}
