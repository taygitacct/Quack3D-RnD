using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x020006C7 RID: 1735
public class UIQuestDetail : MonoBehaviour
{
	// Token: 0x0600322F RID: 12847 RVA: 0x00161548 File Offset: 0x0015F748
	public void Init()
	{
		Session.MyPlayerData.QuestAdded += this.OnQuestAdded;
		Session.MyPlayerData.QuestRemoved += this.OnQuestRemoved;
		Session.MyPlayerData.QuestObjectiveUpdated += this.OnQuestObjectiveUpdated;
		Session.MyPlayerData.CurrentlyTrackedQuestUpdated += this.OnCurrentlyTrackedQuestUpdated;
		UIEventListener uieventListener = UIEventListener.Get(this.btnAction.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnTrack.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnTrackQuest));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnTeleport.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnTeleportClick));
		this.itemGOs = new List<UIItem>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003230 RID: 12848 RVA: 0x00161675 File Offset: 0x0015F875
	public void LoadQuest(QuestMode mode, Quest quest, List<int> turninIDs)
	{
		this.quest = quest;
		this.Mode = mode;
		this.turninIDs = turninIDs;
		this.ChosenRewardIDs.Clear();
		this.refresh();
	}

	// Token: 0x06003231 RID: 12849 RVA: 0x001616A0 File Offset: 0x0015F8A0
	private void refresh()
	{
		this.btnAction.enabled = true;
		this.status = UIQuestDetail.QuestStatus.Ok;
		if (Session.MyPlayerData.CurQuests.Contains(this.quest.ID))
		{
			if ((this.quest.TurnInType == QuestTurnInType.Auto || this.quest.TurnInType == QuestTurnInType.Anywhere || (this.Mode == QuestMode.Quest && this.turninIDs.Contains(this.quest.ID))) && Session.MyPlayerData.IsQuestComplete(this.quest.ID))
			{
				this.status = UIQuestDetail.QuestStatus.Turnin;
			}
			else if (!this.quest.Auto && this.Mode != QuestMode.Quest)
			{
				this.status = UIQuestDetail.QuestStatus.Abandon;
			}
		}
		else
		{
			this.status = UIQuestDetail.QuestStatus.Accept;
			if (!Session.MyPlayerData.IsQuestAcceptable(this.quest))
			{
				this.btnAction.GetComponent<UISprite>().color = Color.gray;
			}
			else
			{
				this.btnAction.GetComponent<UISprite>().color = Color.white;
			}
		}
		this.UIButtonGlowParticle.gameObject.SetActive(this.status == UIQuestDetail.QuestStatus.Accept || this.status == UIQuestDetail.QuestStatus.Turnin);
		foreach (UIItem uiitem in this.itemGOs)
		{
			this.itemGOpool.Release(uiitem.gameObject);
			uiitem.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		this.shortDesc.text = this.quest.DisplayName;
		string text = (this.status == UIQuestDetail.QuestStatus.Turnin) ? this.quest.EndNPCName : this.quest.StartNPCName;
		string text2 = (this.status == UIQuestDetail.QuestStatus.Turnin) ? this.quest.EndText : this.quest.StartText;
		if (!string.IsNullOrEmpty(text2))
		{
			this.description.text = "";
			if (!string.IsNullOrEmpty(text))
			{
				this.description.text = "[d8000d][b]" + text + "[/b][-]\n";
			}
			UILabel uilabel = this.description;
			uilabel.text = uilabel.text + "[222222]" + Entities.Instance.me.ScrubText(text2) + "[-]";
			while (this.description.height < 60)
			{
				UILabel uilabel2 = this.description;
				uilabel2.text += "\n";
			}
			this.description.gameObject.SetActive(true);
			this.speechBubbleArrow.SetActive(this.Mode == QuestMode.Quest);
		}
		else
		{
			this.description.gameObject.SetActive(false);
			this.speechBubbleArrow.SetActive(false);
		}
		this.white.ResetAndUpdateAnchors();
		if (this.quest.Objectives.Count > 1)
		{
			this.objectiveLabel.text = "    Objectives";
		}
		else
		{
			this.objectiveLabel.text = "    Objective";
		}
		string text3 = "";
		foreach (QuestObjective qo in this.quest.Objectives)
		{
			text3 = text3 + Session.MyPlayerData.GetQuestObjectiveProgressText(qo) + "\n";
		}
		if (text3.Length > 0)
		{
			text3 = text3.Substring(0, text3.Length - 1);
		}
		this.objectives.text = text3;
		if (Session.MyPlayerData.GoldMultiplier != 1f)
		{
			float num = (float)this.quest.GoldReward() / Session.MyPlayerData.GoldMultiplier;
			this.rewardGold.text = ((int)num).ToString() + " + " + ((int)((float)this.quest.GoldReward() - num)).ToString();
		}
		else
		{
			this.rewardGold.text = this.quest.GoldReward().ToString();
		}
		if (Session.MyPlayerData.XPMultiplier != 1f)
		{
			float num2 = (float)this.quest.XPReward() / Session.MyPlayerData.XPMultiplier;
			this.rewardXP.text = ((int)num2).ToString() + " + " + ((int)((float)this.quest.XPReward() - num2)).ToString();
		}
		else
		{
			this.rewardXP.text = this.quest.XPReward().ToString();
		}
		int num3 = this.quest.ClassXPReward(Entities.Instance.me.Level, Entities.Instance.me.EquippedClassRank);
		float num4 = (float)num3 / Session.MyPlayerData.CXPMultiplier;
		if (Session.MyPlayerData.CXPMultiplier != 1f)
		{
			this.rewardClassXP.text = ((int)num4).ToString() + " + " + ((int)((float)num3 - num4)).ToString();
		}
		else
		{
			this.rewardClassXP.text = num3.ToString();
		}
		this.classXPLabel.gameObject.SetActive(num3 > 0);
		this.rewardClassXP.gameObject.SetActive(num3 > 0);
		this.rewardTable.Reposition();
		if (this.quest.ClaimableRewards.Count == 0)
		{
			this.grid.gameObject.SetActive(false);
		}
		else
		{
			foreach (QuestRewardItem item in this.quest.ClaimableRewards)
			{
				GameObject gameObject = this.itemGOpool.Get();
				gameObject.transform.SetParent(this.grid.transform, false);
				gameObject.SetActive(true);
				UIItem component = gameObject.GetComponent<UIItem>();
				component.Init(item);
				component.Clicked += this.OnItemClicked;
				component.CheckIcon.spriteName = "aq3d-ui-checkmark";
				this.itemGOs.Add(component);
				if (this.status == UIQuestDetail.QuestStatus.Turnin && this.quest.QuestRewardType == QuestRewardType.Choice)
				{
					component.IsPulsing = true;
				}
			}
			this.grid.gameObject.SetActive(true);
			this.grid.Reposition();
		}
		this.TrackQuestContainer.SetActive(Session.MyPlayerData.HasQuest(this.quest.ID));
		this.UpdateTrackButton();
		this.questAction.text = UIQuestDetail.StatusText[(int)this.status];
		if (this.status == UIQuestDetail.QuestStatus.Accept && this.quest.IsSagaQuest && this.quest.QSValue == 0)
		{
			this.questAction.text = "Start Saga!";
		}
		int num5 = this.quest.QuestRewardOptionQty - this.ChosenRewardIDs.Count;
		if (num5 == 1 && this.quest.QuestRewardType == QuestRewardType.Choice)
		{
			if (this.status == UIQuestDetail.QuestStatus.Turnin)
			{
				this.itemReward.text = "Select " + num5.ToString() + " reward!";
			}
			else
			{
				this.itemReward.text = "Select " + num5.ToString() + " reward upon completion!";
			}
		}
		else if (num5 >= 2 && this.quest.QuestRewardType == QuestRewardType.Choice)
		{
			if (this.status == UIQuestDetail.QuestStatus.Turnin)
			{
				this.itemReward.text = "Select " + num5.ToString() + " rewards!";
			}
			else
			{
				this.itemReward.text = "Select " + num5.ToString() + " rewards upon completion!";
			}
		}
		else if (this.quest.QuestRewardType == QuestRewardType.Random)
		{
			this.itemReward.text = "Receive " + this.quest.QuestRewardOptionQty.ToString() + " random reward";
			if (this.quest.QuestRewardOptionQty > 1)
			{
				UILabel uilabel3 = this.itemReward;
				uilabel3.text += "s!";
			}
			else
			{
				UILabel uilabel4 = this.itemReward;
				uilabel4.text += "!";
			}
		}
		else
		{
			this.itemReward.text = "Item Reward";
			if (this.quest.ClaimableRewards.Count > 1)
			{
				UILabel uilabel5 = this.itemReward;
				uilabel5.text += "s!";
			}
			else
			{
				UILabel uilabel6 = this.itemReward;
				uilabel6.text += "!";
			}
		}
		this.TurninTextContainer.gameObject.SetActive(false);
		this.turninText.gameObject.SetActive(false);
		if (Session.MyPlayerData.IsQuestComplete(this.quest.ID))
		{
			if (this.quest.TurnInType == QuestTurnInType.QuestGiver && this.status != UIQuestDetail.QuestStatus.Turnin)
			{
				this.TurninTextContainer.gameObject.SetActive(true);
				this.turninText.gameObject.SetActive(true);
				if (!string.IsNullOrEmpty(this.quest.TurninText))
				{
					this.turninText.text = Entities.Instance.me.ScrubText(this.quest.TurninText);
				}
				else
				{
					NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.quest.TurnInNpcSpawnId);
					if (npcBySpawnId != null)
					{
						if (this.quest.EndNPCName != "")
						{
							this.turninText.text = string.Concat(new string[]
							{
								"Return to ",
								this.quest.EndNPCName,
								" in ",
								this.quest.EndMapName,
								"."
							});
						}
						if (this.quest.MapID == Game.CurrentAreaID && this.quest.TurnInNpcCellId == Game.CurrentCellID)
						{
							this.turninText.text = string.Concat(new string[]
							{
								"Return to ",
								npcBySpawnId.name,
								" in ",
								this.quest.EndMapName,
								"."
							});
						}
						else
						{
							this.turninText.text = "Return to " + this.quest.EndMapName + ".";
						}
					}
					else
					{
						this.turninText.text = "Return to " + this.quest.EndMapName + ".";
					}
				}
			}
		}
		else if (Session.MyPlayerData.HasQuest(this.quest.ID))
		{
			foreach (QuestObjective questObjective in this.quest.Objectives)
			{
				if (Session.MyPlayerData.IsQuestObjectiveInProgress(this.quest.ID, questObjective.ID))
				{
					if (!questObjective.IsMapHidden && questObjective.MapID != Game.CurrentAreaID)
					{
						this.turninText.gameObject.SetActive(true);
						this.turninText.text = "Travel to " + questObjective.MapName + ".";
						break;
					}
					break;
				}
			}
		}
		if (Entities.Instance.me.Level < this.quest.RequiredLevel)
		{
			this.lvlRequirement.enabled = true;
			this.lvlRequirement.text = "Requires Level " + this.quest.RequiredLevel.ToString();
			this.lvlRequirement.color = UIQuestDetail.Red;
		}
		else if (this.quest.IsScaling && Entities.Instance.me.ScaledLevel < Entities.Instance.me.Level)
		{
			this.lvlRequirement.enabled = true;
			this.lvlRequirement.text = "Rewards Scaled to Level " + Entities.Instance.me.GetRelativeLevel(Levels.GetScaledLevel(Entities.Instance.me.Level, this.quest.MapLevel, this.quest.MapMaxLevel), this.quest.Level).ToString();
			this.lvlRequirement.color = UIQuestDetail.Green;
		}
		else
		{
			this.lvlRequirement.enabled = false;
			this.lvlRequirement.text = "";
		}
		this.table.Reposition();
		this.scrollview.ResetPosition();
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x00162358 File Offset: 0x00160558
	private bool CheckBagSpaceForChosenRewards()
	{
		if (!Session.MyPlayerData.HasRoomInInventory((from x in this.quest.ClaimableRewards
		where this.ChosenRewardIDs.Contains(x.ID)
		where !x.IsUnique || (x.IsUnique && Session.MyPlayerData.GetItemCount(x.ID) == 0)
		select x).ToList<Item>()))
		{
			MessageBox.Show("Not Enough Space", "Not enough bag space for the quest rewards!", null);
			return false;
		}
		return true;
	}

	// Token: 0x06003233 RID: 12851 RVA: 0x001623F0 File Offset: 0x001605F0
	private void FinishCompletion()
	{
		if (this.quest.QuestRewardType == QuestRewardType.Choice)
		{
			if (!this.CheckBagSpaceForChosenRewards())
			{
				return;
			}
			Game.Instance.SendQuestCompleteRequest(this.quest.ID, this.ChosenRewardIDs);
		}
		if (this.quest.QuestRewardType == QuestRewardType.Random)
		{
			Game.Instance.SendQuestCompleteRequest(this.quest.ID);
			return;
		}
		Game.Instance.SendQuestCompleteRequest(this.quest.ID);
	}

	// Token: 0x06003234 RID: 12852 RVA: 0x00162468 File Offset: 0x00160668
	private void Complete()
	{
		if (Session.MyPlayerData.CanSendUniqueRewardToBank(this.quest))
		{
			MessageBox.Show("Quest Reward", "One or more unique items given in this quest reward are in your bank.\n\nTransferring these reward items to your bank...", "Okay!", delegate()
			{
				this.FinishCompletion();
			});
			return;
		}
		this.FinishCompletion();
	}

	// Token: 0x06003235 RID: 12853 RVA: 0x001624A4 File Offset: 0x001606A4
	private void OnBtnActionClick(GameObject go)
	{
		switch (this.status)
		{
		case UIQuestDetail.QuestStatus.Accept:
		{
			if (Session.MyPlayerData.IsQuestAcceptable(this.quest))
			{
				Game.Instance.SendQuestAcceptRequest(this.quest.ID);
				return;
			}
			string questLockInfo = Session.MyPlayerData.GetQuestLockInfo(this.quest);
			if (!string.IsNullOrEmpty(questLockInfo))
			{
				Notification.ShowWarning(questLockInfo, 3f);
				return;
			}
			break;
		}
		case UIQuestDetail.QuestStatus.Abandon:
			Confirmation.Show("Abandon", "You will lose any progress on this quest. Are you sure you want to abandon the quest?", delegate(bool conf)
			{
				if (conf)
				{
					Game.Instance.SendQuestAbandonRequest(this.quest.ID);
				}
			}, false, true, false);
			return;
		case UIQuestDetail.QuestStatus.Turnin:
		{
			string text = Session.MyPlayerData.CanTurnIn(this.quest, this.ChosenRewardIDs);
			if (string.IsNullOrEmpty(text))
			{
				if (this.quest.QuestRewardType == QuestRewardType.Choice && this.ChosenRewardIDs.Count < this.quest.QuestRewardOptionQty)
				{
					Notification.ShowText("You must select the listed amount of rewards before turning in this quest", 3f);
					return;
				}
				this.Complete();
				this.btnAction.enabled = false;
				return;
			}
			else
			{
				if (text.Equals("Unique item is at max stack", StringComparison.CurrentCulture))
				{
					Confirmation.Show("Quest Reward", "You already have the maximum amount of one or more of these unique item rewards.\n\nYou will not receive any more!\n\nDo you still want to turn in this quest?", delegate(bool b)
					{
						if (b)
						{
							this.Complete();
						}
						this.btnAction.enabled = false;
					}, false, true, false);
					return;
				}
				Notification.ShowText(text, 3f);
				return;
			}
			break;
		}
		default:
			this.uiquest.Back();
			break;
		}
	}

	// Token: 0x06003236 RID: 12854 RVA: 0x001625E7 File Offset: 0x001607E7
	private void OnQuestAdded(int questID)
	{
		if (this.quest.ID == questID)
		{
			this.refresh();
		}
	}

	// Token: 0x06003237 RID: 12855 RVA: 0x001625FD File Offset: 0x001607FD
	private void OnQuestRemoved(int questID)
	{
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x001625FF File Offset: 0x001607FF
	private void OnQuestObjectiveUpdated(int questID, int qoID)
	{
		if (this.quest.ID == questID)
		{
			this.refresh();
		}
	}

	// Token: 0x06003239 RID: 12857 RVA: 0x00162618 File Offset: 0x00160818
	public void Destroy()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestAdded -= this.OnQuestAdded;
			Session.MyPlayerData.QuestRemoved -= this.OnQuestRemoved;
			Session.MyPlayerData.QuestObjectiveUpdated -= this.OnQuestObjectiveUpdated;
			Session.MyPlayerData.CurrentlyTrackedQuestUpdated -= this.OnCurrentlyTrackedQuestUpdated;
			this.ChosenRewardIDs.Clear();
		}
	}

	// Token: 0x170004E9 RID: 1257
	// (get) Token: 0x0600323A RID: 12858 RVA: 0x0016268F File Offset: 0x0016088F
	// (set) Token: 0x0600323B RID: 12859 RVA: 0x00162697 File Offset: 0x00160897
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(value);
			}
		}
	}

	// Token: 0x0600323C RID: 12860 RVA: 0x001626B5 File Offset: 0x001608B5
	private void OnTrackQuest(GameObject go)
	{
		if (Session.MyPlayerData.CurrentlyTrackedQuest == this.quest)
		{
			Notification.ShowText("You are already tracking this quest.", 3f);
			return;
		}
		Session.MyPlayerData.TrackQuest(this.quest.ID);
	}

	// Token: 0x0600323D RID: 12861 RVA: 0x001626F0 File Offset: 0x001608F0
	private void OnTeleportClick(GameObject go)
	{
		if (this.quest == null)
		{
			return;
		}
		if (this.quest.TargetMapId == 344)
		{
			Notification.ShowText("Target map unknown.", 3f);
			return;
		}
		if (Game.Instance.AreaData.id == this.quest.TargetMapId)
		{
			Notification.ShowText("You are already in this map.", 3f);
			return;
		}
		Game.Instance.SendAreaJoinRequest(this.quest.TargetMapId, false, false);
	}

	// Token: 0x0600323E RID: 12862 RVA: 0x0016276B File Offset: 0x0016096B
	private void OnCurrentlyTrackedQuestUpdated(Quest trackedQuest)
	{
		this.UpdateTrackButton();
	}

	// Token: 0x0600323F RID: 12863 RVA: 0x00162774 File Offset: 0x00160974
	private void UpdateTrackButton()
	{
		if (Session.MyPlayerData.CurrentlyTrackedQuest == this.quest)
		{
			this.btnTrack.defaultColor = UIQuestDetail.DisabledColor;
			this.btnTrack.hover = UIQuestDetail.DisabledColor;
			this.btnTrack.pressed = UIQuestDetail.DisabledColor;
		}
		else
		{
			this.btnTrack.defaultColor = UIQuestDetail.DefaultColor;
			this.btnTrack.hover = UIQuestDetail.DefaultColor;
			this.btnTrack.pressed = UIQuestDetail.DefaultColor;
		}
		this.btnTrack.UpdateColor(true);
	}

	// Token: 0x06003240 RID: 12864 RVA: 0x00162820 File Offset: 0x00160A20
	private void OnItemClicked(UIItem selectedItem)
	{
		if (this.quest.QuestRewardType == QuestRewardType.Choice && this.status == UIQuestDetail.QuestStatus.Turnin)
		{
			if (selectedItem != null)
			{
				if (this.ChosenRewardIDs.Contains(selectedItem.Item.ID))
				{
					return;
				}
				if (this.ChosenRewardIDs.Count >= this.quest.QuestRewardOptionQty)
				{
					this.ChosenRewardIDs.Dequeue();
				}
				this.ChosenRewardIDs.Enqueue(selectedItem.Item.ID);
				using (List<UIItem>.Enumerator enumerator = this.itemGOs.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						UIItem uiitem = enumerator.Current;
						if (this.ChosenRewardIDs.Contains(uiitem.Item.ID) && this.status == UIQuestDetail.QuestStatus.Turnin)
						{
							uiitem.CheckIcon.gameObject.SetActive(true);
							uiitem.Highlight.gameObject.SetActive(true);
						}
						else
						{
							uiitem.CheckIcon.gameObject.SetActive(false);
							uiitem.Highlight.gameObject.SetActive(false);
						}
						uiitem.IsPulsing = false;
					}
					goto IL_11A;
				}
				return;
				IL_11A:
				int num = this.quest.QuestRewardOptionQty - this.ChosenRewardIDs.Count;
				if (num == 1 && this.quest.QuestRewardType == QuestRewardType.Choice && this.status == UIQuestDetail.QuestStatus.Turnin)
				{
					this.itemReward.text = "Select " + num.ToString() + " more item!";
					return;
				}
				if (num >= 2 && this.quest.QuestRewardType == QuestRewardType.Choice && this.status == UIQuestDetail.QuestStatus.Turnin)
				{
					this.itemReward.text = "Select " + num.ToString() + " more items!";
					return;
				}
				if (this.quest.QuestRewardType == QuestRewardType.Random && this.status == UIQuestDetail.QuestStatus.Turnin)
				{
					this.itemReward.text = "Receive " + this.quest.QuestRewardOptionQty.ToString() + " of these items:";
					return;
				}
				if (this.quest.QuestRewardType != QuestRewardType.Choice)
				{
					this.itemReward.text = "Item Rewards";
					return;
				}
				if (this.quest.QuestRewardOptionQty > 1)
				{
					this.itemReward.text = "Rewards have been selected!";
					return;
				}
				this.itemReward.text = "Reward has been selected!";
				return;
			}
			return;
		}
	}

	// Token: 0x0400302D RID: 12333
	private static Color32 DefaultColor = new Color32(141, 89, 49, byte.MaxValue);

	// Token: 0x0400302E RID: 12334
	private static Color32 DisabledColor = new Color32(142, 124, 110, byte.MaxValue);

	// Token: 0x0400302F RID: 12335
	private static Color32 Green = new Color32(56, 118, 29, byte.MaxValue);

	// Token: 0x04003030 RID: 12336
	private static Color32 Red = new Color32(200, 0, 0, byte.MaxValue);

	// Token: 0x04003031 RID: 12337
	private const int UnknownMapID = 344;

	// Token: 0x04003032 RID: 12338
	public static List<string> StatusText = new List<string>
	{
		"Accept",
		"Abandon",
		"Turn In",
		"OK"
	};

	// Token: 0x04003033 RID: 12339
	private UIQuestDetail.QuestStatus status;

	// Token: 0x04003034 RID: 12340
	public Quest quest;

	// Token: 0x04003035 RID: 12341
	private QuestMode Mode;

	// Token: 0x04003036 RID: 12342
	public UIQuest uiquest;

	// Token: 0x04003037 RID: 12343
	public UIScrollView scrollview;

	// Token: 0x04003038 RID: 12344
	public UITable table;

	// Token: 0x04003039 RID: 12345
	public UIGrid grid;

	// Token: 0x0400303A RID: 12346
	public UILabel description;

	// Token: 0x0400303B RID: 12347
	public UILabel lvlRequirement;

	// Token: 0x0400303C RID: 12348
	public UILabel objectiveLabel;

	// Token: 0x0400303D RID: 12349
	public UILabel objectives;

	// Token: 0x0400303E RID: 12350
	public UITable rewardTable;

	// Token: 0x0400303F RID: 12351
	public UILabel classXPLabel;

	// Token: 0x04003040 RID: 12352
	public UILabel rewardGold;

	// Token: 0x04003041 RID: 12353
	public UILabel rewardXP;

	// Token: 0x04003042 RID: 12354
	public UILabel rewardClassXP;

	// Token: 0x04003043 RID: 12355
	public UILabel questAction;

	// Token: 0x04003044 RID: 12356
	public UILabel shortDesc;

	// Token: 0x04003045 RID: 12357
	public UILabel turninText;

	// Token: 0x04003046 RID: 12358
	public UILabel itemReward;

	// Token: 0x04003047 RID: 12359
	public UIButton btnAction;

	// Token: 0x04003048 RID: 12360
	public GameObject TrackQuestContainer;

	// Token: 0x04003049 RID: 12361
	public GameObject TurninTextContainer;

	// Token: 0x0400304A RID: 12362
	public UIButton btnTeleport;

	// Token: 0x0400304B RID: 12363
	public UIButton btnTrack;

	// Token: 0x0400304C RID: 12364
	public GameObject itemGOprefab;

	// Token: 0x0400304D RID: 12365
	public GameObject speechBubbleArrow;

	// Token: 0x0400304E RID: 12366
	public UISprite white;

	// Token: 0x0400304F RID: 12367
	private List<UIItem> itemGOs;

	// Token: 0x04003050 RID: 12368
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04003051 RID: 12369
	public UIButtonGlowParticle UIButtonGlowParticle;

	// Token: 0x04003052 RID: 12370
	private List<int> turninIDs;

	// Token: 0x04003053 RID: 12371
	public UIItem uiSelectedItem;

	// Token: 0x04003054 RID: 12372
	public Queue<int> ChosenRewardIDs = new Queue<int>();

	// Token: 0x04003055 RID: 12373
	private bool visible;

	// Token: 0x02000DB9 RID: 3513
	private enum QuestStatus
	{
		// Token: 0x040051D7 RID: 20951
		Accept,
		// Token: 0x040051D8 RID: 20952
		Abandon,
		// Token: 0x040051D9 RID: 20953
		Turnin,
		// Token: 0x040051DA RID: 20954
		Ok
	}
}
