using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006C6 RID: 1734
public class UIQuest : UIMenuWindow
{
	// Token: 0x0600321B RID: 12827 RVA: 0x00160A86 File Offset: 0x0015EC86
	public static void ShowQuests(List<int> acceptQuestIds, List<int> turnInQuestIds)
	{
		UIQuest.Load(QuestMode.Quest, acceptQuestIds, turnInQuestIds);
	}

	// Token: 0x0600321C RID: 12828 RVA: 0x00160A90 File Offset: 0x0015EC90
	public static void ShowLog()
	{
		Session.MyPlayerData.LoadQuestAreas();
		List<int> turnInQuestIds = (from p in Session.MyPlayerData.CurQuests
		where Quests.Get(p) != null
		select p).ToList<int>();
		UIQuest.Load(QuestMode.Log, turnInQuestIds, turnInQuestIds);
	}

	// Token: 0x0600321D RID: 12829 RVA: 0x00160AE4 File Offset: 0x0015ECE4
	public static void ShowLog(Quest quest)
	{
		Session.MyPlayerData.LoadQuestAreas();
		List<int> turnInQuestIds = (from p in Session.MyPlayerData.CurQuests
		where Quests.Get(p) != null
		select p).ToList<int>();
		UIQuest.Load(QuestMode.Tracker, turnInQuestIds, turnInQuestIds);
		if (quest != null)
		{
			UIQuest.instance.ShowDetail(quest);
		}
	}

	// Token: 0x0600321E RID: 12830 RVA: 0x00160B48 File Offset: 0x0015ED48
	private static void Load(QuestMode mode, List<int> acceptQuestIDs, List<int> turnInQuestIds)
	{
		if (UIQuest.instance == null)
		{
			UIQuest.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Quest"), UIManager.Instance.transform).GetComponent<UIQuest>();
			UIQuest.instance.Init();
		}
		UIQuest.instance.acceptQuestIDs = acceptQuestIDs;
		UIQuest.instance.turnInQuestIDs = turnInQuestIds;
		List<int> ids = (from x in UIQuest.instance.GetNpcQuestIds()
		where x > 0
		select x).ToList<int>();
		UIQuest.instance.LoadQuests(mode, ids);
	}

	// Token: 0x0600321F RID: 12831 RVA: 0x00160BE5 File Offset: 0x0015EDE5
	public static void Toggle()
	{
		if (UIQuest.instance == null)
		{
			UIQuest.ShowLog();
			return;
		}
		UIQuest.instance.Close();
	}

	// Token: 0x06003220 RID: 12832 RVA: 0x00160C04 File Offset: 0x0015EE04
	public void OnQuestLoaded()
	{
		if (this.missingQuestIDs.Count > 0)
		{
			using (List<int>.Enumerator enumerator = this.missingQuestIDs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!Quests.HasKey(enumerator.Current))
					{
						return;
					}
				}
			}
			this.refresh();
		}
	}

	// Token: 0x06003221 RID: 12833 RVA: 0x00160C6C File Offset: 0x0015EE6C
	protected override void Init()
	{
		base.Init();
		this.uiQuestDetail.Init();
		Game.Instance.QuestLoaded += this.OnQuestLoaded;
		Session.MyPlayerData.QuestRemoved += this.OnQuestRemoved;
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIQuestListItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		for (int i = 0; i < this.CategoryButtons.Length; i++)
		{
			int category = i;
			UIEventListener uieventListener = UIEventListener.Get(this.CategoryButtons[i].gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(delegate(GameObject go)
			{
				this.SetCategory(category);
			}));
		}
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x06003222 RID: 12834 RVA: 0x00160D84 File Offset: 0x0015EF84
	private List<int> GetNpcQuestIds()
	{
		List<int> list = new List<int>();
		foreach (int item in this.acceptQuestIDs)
		{
			list.Add(item);
		}
		foreach (int num in this.turnInQuestIDs)
		{
			if (Session.MyPlayerData.IsQuestComplete(num))
			{
				list.Add(num);
			}
		}
		return list.Distinct<int>().ToList<int>();
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x00160E38 File Offset: 0x0015F038
	private void OnQuestRemoved(int questID)
	{
		if (this.mode != QuestMode.Quest)
		{
			this.acceptQuestIDs.Remove(questID);
			this.turnInQuestIDs.Remove(questID);
		}
		this.refresh();
		if (this.uiQuestDetail.Visible && this.uiQuestDetail.quest.ID == questID)
		{
			this.Back();
		}
	}

	// Token: 0x06003224 RID: 12836 RVA: 0x00160E94 File Offset: 0x0015F094
	private void LoadQuests(QuestMode mode, List<int> IDs)
	{
		this.mode = mode;
		this.allQuestIDs = IDs;
		this.lblTitle.text = ((mode == QuestMode.Quest) ? "Quests" : "Quest Log");
		this.CategoryButtonsContainer.SetActive(mode > QuestMode.Quest);
		this.missingQuestIDs = new List<int>();
		foreach (int num in this.allQuestIDs)
		{
			if (!Quests.HasKey(num))
			{
				this.missingQuestIDs.Add(num);
			}
		}
		if (this.missingQuestIDs.Count > 0)
		{
			Game.Instance.SendQuestLoadRequest(this.missingQuestIDs);
			return;
		}
		this.refresh();
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x00160F5C File Offset: 0x0015F15C
	public void SetCategory(int category)
	{
		this.Category = (QuestCategory)category;
		this.refresh();
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x00160F6C File Offset: 0x0015F16C
	public void refresh()
	{
		for (int i = 0; i < this.CategoryButtons.Length; i++)
		{
			bool flag = i == (int)this.Category;
			this.CategoryButtons[i].defaultColor = (flag ? this.SelectedCategorySpriteColor : this.UnselectedCategorySpriteColor);
			this.CategoryButtons[i].GetComponentInChildren<UISprite>().transform.localScale = (flag ? (Vector3.one * 1.2f) : Vector3.one);
			this.CategoryButtons[i].GetComponentInChildren<UILabel>().fontSize = (flag ? 14 : 12);
		}
		this.availableQuests.Clear();
		this.allQuestIDs = this.GetNpcQuestIds();
		foreach (int id in this.allQuestIDs)
		{
			Quest quest = Quests.Get(id);
			if (quest != null && ((this.mode == QuestMode.Log && (this.Category == QuestCategory.All || quest.IsInCategory(this.Category))) || (this.mode == QuestMode.Quest && Session.MyPlayerData.IsQuestAvailable(quest)) || (this.mode == QuestMode.Tracker && (Session.MyPlayerData.HasQuest(quest.ID) || Session.MyPlayerData.AvailableQuest == quest))))
			{
				this.availableQuests.Add(quest);
			}
		}
		if (this.mode != QuestMode.Log && this.availableQuests.Count == 0)
		{
			this.Back();
		}
		else if (this.availableQuests.Count == 1)
		{
			this.ShowDetail(this.availableQuests[0]);
		}
		else if (this.mode == QuestMode.Quest)
		{
			Quest quest2 = (from p in this.availableQuests
			where Session.MyPlayerData.IsQuestComplete(p.ID)
			select p).FirstOrDefault<Quest>();
			if (quest2 != null)
			{
				this.ShowDetail(quest2);
			}
		}
		foreach (UIQuestListItem uiquestListItem in this.itemGOs)
		{
			this.itemGOpool.Release(uiquestListItem.gameObject);
			uiquestListItem.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		this.availableQuests = (from x in this.availableQuests
		group x by x.TargetMapName).OrderBy(delegate(IGrouping<string, Quest> x)
		{
			if (!(x.Key == Game.Instance.AreaData.displayName))
			{
				return 1;
			}
			return 0;
		}).ThenBy((IGrouping<string, Quest> x) => x.Key).SelectMany((IGrouping<string, Quest> x) => x.ToList<Quest>()).ToList<Quest>();
		if (Session.MyPlayerData.CurrentlyTrackedQuest != null)
		{
			Quest quest3 = this.availableQuests.Find((Quest p) => p.ID == Session.MyPlayerData.CurrentlyTrackedQuest.ID);
			if (quest3 != null)
			{
				this.availableQuests.Remove(quest3);
				this.availableQuests.Insert(0, quest3);
			}
		}
		foreach (Quest quest4 in this.availableQuests)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIQuestListItem component = gameObject.GetComponent<UIQuestListItem>();
			component.Init(quest4);
			component.Clicked += this.OnItemClicked;
			this.itemGOs.Add(component);
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x0016136C File Offset: 0x0015F56C
	private void OnItemClicked(UIQuestListItem si)
	{
		if (this.selectedItem != null)
		{
			this.selectedItem.Selected = false;
		}
		this.selectedItem = si;
		this.selectedItem.Selected = true;
		this.ShowDetail(this.selectedItem.quest);
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x001613AC File Offset: 0x0015F5AC
	private void ShowDetail(Quest quest)
	{
		this.ShowQuestDetail();
		this.uiQuestDetail.LoadQuest(this.mode, quest, this.turnInQuestIDs);
	}

	// Token: 0x06003229 RID: 12841 RVA: 0x001613CC File Offset: 0x0015F5CC
	protected override void Destroy()
	{
		Game.Instance.QuestLoaded -= this.OnQuestLoaded;
		Session.MyPlayerData.QuestRemoved -= this.OnQuestRemoved;
		this.uiQuestDetail.Destroy();
		for (int i = 0; i < this.CategoryButtons.Length; i++)
		{
			UIEventListener.Get(this.CategoryButtons[i].gameObject).Clear();
		}
		base.Destroy();
		UIQuest.instance = null;
	}

	// Token: 0x0600322A RID: 12842 RVA: 0x00161446 File Offset: 0x0015F646
	public override void OnBackClick(GameObject go)
	{
		this.Back();
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x0016144E File Offset: 0x0015F64E
	public override void Back()
	{
		if (this.uiQuestDetail.Visible && this.mode != QuestMode.Quest && this.availableQuests.Count > 1)
		{
			this.ShowQuestList();
			UIQuest.ShowLog();
			return;
		}
		base.Back();
	}

	// Token: 0x0600322C RID: 12844 RVA: 0x00161488 File Offset: 0x0015F688
	public void ShowQuestList()
	{
		for (int i = 0; i < this.CategoryButtons.Length; i++)
		{
			this.CategoryButtons[i].gameObject.SetActive(true);
		}
		this.QuestList.SetActive(true);
		this.uiQuestDetail.Visible = false;
	}

	// Token: 0x0600322D RID: 12845 RVA: 0x001614D4 File Offset: 0x0015F6D4
	public void ShowQuestDetail()
	{
		for (int i = 0; i < this.CategoryButtons.Length; i++)
		{
			this.CategoryButtons[i].gameObject.SetActive(false);
		}
		this.QuestList.SetActive(false);
		this.uiQuestDetail.Visible = true;
	}

	// Token: 0x04003017 RID: 12311
	private static UIQuest instance;

	// Token: 0x04003018 RID: 12312
	public UILabel lblTitle;

	// Token: 0x04003019 RID: 12313
	public GameObject itemGOprefab;

	// Token: 0x0400301A RID: 12314
	public UIQuestDetail uiQuestDetail;

	// Token: 0x0400301B RID: 12315
	public GameObject QuestList;

	// Token: 0x0400301C RID: 12316
	public GameObject CategoryButtonsContainer;

	// Token: 0x0400301D RID: 12317
	public UIButton[] CategoryButtons;

	// Token: 0x0400301E RID: 12318
	public QuestCategory Category;

	// Token: 0x0400301F RID: 12319
	public Color SelectedCategorySpriteColor;

	// Token: 0x04003020 RID: 12320
	public Color UnselectedCategorySpriteColor;

	// Token: 0x04003021 RID: 12321
	public Color SelectedCategoryLabelColor;

	// Token: 0x04003022 RID: 12322
	public Color UnselectedCategoryLabelColor;

	// Token: 0x04003023 RID: 12323
	private QuestMode mode;

	// Token: 0x04003024 RID: 12324
	private List<int> allQuestIDs;

	// Token: 0x04003025 RID: 12325
	private List<int> missingQuestIDs;

	// Token: 0x04003026 RID: 12326
	private List<Quest> availableQuests = new List<Quest>();

	// Token: 0x04003027 RID: 12327
	private Transform container;

	// Token: 0x04003028 RID: 12328
	private List<UIQuestListItem> itemGOs;

	// Token: 0x04003029 RID: 12329
	private UIQuestListItem selectedItem;

	// Token: 0x0400302A RID: 12330
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x0400302B RID: 12331
	private List<int> acceptQuestIDs = new List<int>();

	// Token: 0x0400302C RID: 12332
	private List<int> turnInQuestIDs = new List<int>();
}
