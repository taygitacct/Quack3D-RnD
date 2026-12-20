using System;
using UnityEngine;

// Token: 0x020006C8 RID: 1736
public class UIQuestListItem : MonoBehaviour
{
	// Token: 0x140000E3 RID: 227
	// (add) Token: 0x06003247 RID: 12871 RVA: 0x00162B7C File Offset: 0x00160D7C
	// (remove) Token: 0x06003248 RID: 12872 RVA: 0x00162BB4 File Offset: 0x00160DB4
	public event Action<UIQuestListItem> Clicked;

	// Token: 0x06003249 RID: 12873 RVA: 0x00162BE9 File Offset: 0x00160DE9
	public void Init(Quest quest)
	{
		this.quest = quest;
		this.Refresh();
	}

	// Token: 0x0600324A RID: 12874 RVA: 0x00162BF8 File Offset: 0x00160DF8
	private void Refresh()
	{
		if (this.quest == null)
		{
			return;
		}
		this.lblName.text = this.quest.DisplayName;
		this.lblName.color = this.quest.DisplayColor;
		this.lblZone.text = this.quest.TargetMapName;
		this.lblZone.color = this.quest.DisplayColor.SetAlpha(0.8f);
		this.SprComplete.gameObject.SetActive(Session.MyPlayerData.IsQuestComplete(this.quest.ID));
		this.SprAvailable.gameObject.SetActive(Session.MyPlayerData.IsQuestAcceptable(this.quest) && !Session.MyPlayerData.HasQuest(this.quest.ID));
		this.Lock.gameObject.SetActive(!Session.MyPlayerData.IsQuestAcceptable(this.quest));
		bool active = Session.MyPlayerData.CurrentlyTrackedQuest == this.quest;
		this.TrackedIcon.SetActive(active);
		this.TrackedHighlight.SetActive(active);
	}

	// Token: 0x0600324B RID: 12875 RVA: 0x00162D20 File Offset: 0x00160F20
	private void OnEnable()
	{
		Session.MyPlayerData.QuestStateUpdated += this.OnQuestStateUpdated;
		Session.MyPlayerData.CurrentlyTrackedQuestUpdated += this.OnCurrentlyTrackedQuestUpdated;
		this.Refresh();
	}

	// Token: 0x0600324C RID: 12876 RVA: 0x00162D54 File Offset: 0x00160F54
	private void OnQuestStateUpdated()
	{
		this.Refresh();
	}

	// Token: 0x0600324D RID: 12877 RVA: 0x00162D5C File Offset: 0x00160F5C
	private void OnCurrentlyTrackedQuestUpdated(Quest trackedQuest)
	{
		bool active = trackedQuest == this.quest;
		this.TrackedIcon.SetActive(active);
		this.TrackedHighlight.SetActive(active);
	}

	// Token: 0x0600324E RID: 12878 RVA: 0x00162D8B File Offset: 0x00160F8B
	public void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestStateUpdated -= this.OnQuestStateUpdated;
			Session.MyPlayerData.CurrentlyTrackedQuestUpdated -= this.OnCurrentlyTrackedQuestUpdated;
		}
	}

	// Token: 0x0600324F RID: 12879 RVA: 0x00162DC0 File Offset: 0x00160FC0
	private void OnItemDestroyed()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003250 RID: 12880 RVA: 0x00162DCD File Offset: 0x00160FCD
	private void OnClick()
	{
		this.OnClicked();
	}

	// Token: 0x06003251 RID: 12881 RVA: 0x00162DD5 File Offset: 0x00160FD5
	protected void OnClicked()
	{
		Action<UIQuestListItem> clicked = this.Clicked;
		if (clicked == null)
		{
			return;
		}
		clicked(this);
	}

	// Token: 0x170004EA RID: 1258
	// (get) Token: 0x06003252 RID: 12882 RVA: 0x00162DE8 File Offset: 0x00160FE8
	// (set) Token: 0x06003253 RID: 12883 RVA: 0x00162DF0 File Offset: 0x00160FF0
	public bool Selected
	{
		get
		{
			return this.isSelected;
		}
		set
		{
			if (value != this.isSelected)
			{
				this.isSelected = value;
			}
		}
	}

	// Token: 0x04003056 RID: 12374
	public Quest quest;

	// Token: 0x04003057 RID: 12375
	public UISprite Background;

	// Token: 0x04003058 RID: 12376
	public UISprite Lock;

	// Token: 0x04003059 RID: 12377
	public UISprite SprComplete;

	// Token: 0x0400305A RID: 12378
	public UISprite SprAvailable;

	// Token: 0x0400305B RID: 12379
	public UILabel lblName;

	// Token: 0x0400305C RID: 12380
	public UILabel lblZone;

	// Token: 0x0400305D RID: 12381
	public GameObject TrackedIcon;

	// Token: 0x0400305E RID: 12382
	public GameObject TrackedHighlight;

	// Token: 0x0400305F RID: 12383
	private bool isSelected;

	// Token: 0x04003060 RID: 12384
	private bool isEnabled;
}
