using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000748 RID: 1864
public class UIDungeonDetail : MonoBehaviour
{
	// Token: 0x06003594 RID: 13716 RVA: 0x00177A8C File Offset: 0x00175C8C
	private void OnEnable()
	{
		this.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnEnterPublic.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.EnterPublicClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnEnterPrivate.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.EnterPrivateClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnPrivateClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.ClosePrivate));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.CloseClick));
	}

	// Token: 0x06003595 RID: 13717 RVA: 0x00177B64 File Offset: 0x00175D64
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnEnterPublic.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.EnterPublicClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnEnterPrivate.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.EnterPrivateClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnPrivateClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.ClosePrivate));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.CloseClick));
	}

	// Token: 0x06003596 RID: 13718 RVA: 0x00177C38 File Offset: 0x00175E38
	public void Init()
	{
		this.container = this.itemGOprefab.transform.parent;
		if (this.itemGOs == null)
		{
			this.itemGOs = new List<UIDungeonLootItem>();
		}
		if (this.itemGOpool == null)
		{
			this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		}
		this.itemGOprefab.SetActive(false);
		this.lblPrivate.enabled = false;
		this.btnPrivateClose.gameObject.SetActive(false);
		this.mode = UIDungeonDetail.Mode.Default;
	}

	// Token: 0x06003597 RID: 13719 RVA: 0x00177CB8 File Offset: 0x00175EB8
	public void Init(DungeonData data)
	{
		this.dungeon = data;
		this.lblRequirement.text = this.GetRestrictionText();
		this.lblRequirement.gameObject.SetActive(!this.IsAvailable(data));
		this.lblDesc.text = data.map.Description;
		this.lblTitle.text = data.map.DisplayName;
		this.lblLevel.text = string.Format("Level {0}+", data.map.MinLevel);
		if (data.map.IsScaling)
		{
			UILabel uilabel = this.lblLevel;
			uilabel.text += " (Scaled)";
		}
		if (data.map.powerRestriction > 0)
		{
			UILabel uilabel2 = this.lblLevel;
			uilabel2.text += string.Format("\nAverage Power {0}+", data.map.powerRestriction);
		}
		UILabel uilabel3 = this.lblLevel;
		uilabel3.text = uilabel3.text + "\nDifficulty: " + (data.map.IsChallenge ? "Challenge" : "Normal");
		if (data.map.MaxUsers == 1)
		{
			UILabel uilabel4 = this.lblLevel;
			uilabel4.text += "\nSolo Dungeon";
		}
		else
		{
			string str = "1-" + data.map.MaxUsers.ToString();
			if (!data.map.IsDynamicScaling)
			{
				str = data.map.MaxUsers.ToString();
			}
			UILabel uilabel5 = this.lblLevel;
			uilabel5.text = uilabel5.text + "\nRecommended Players: " + str;
		}
		this.mode = UIDungeonDetail.Mode.Default;
		this.UpdateDungeonButtons();
		foreach (UIDungeonLootItem uidungeonLootItem in this.itemGOs)
		{
			this.itemGOpool.Release(uidungeonLootItem.gameObject);
		}
		this.itemGOs.Clear();
		foreach (Item item in data.items)
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIDungeonLootItem component = gameObject.GetComponent<UIDungeonLootItem>();
			component.Init(item);
			this.itemGOs.Add(component);
		}
		this.grid.Reposition();
		this.table.Reposition();
		this.Visible = true;
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x00177F64 File Offset: 0x00176164
	private void UpdateDungeonButtons()
	{
		UIDungeonDetail.Mode mode = this.mode;
		if (mode != UIDungeonDetail.Mode.Default)
		{
			if (mode != UIDungeonDetail.Mode.ChoosePrivate)
			{
				return;
			}
			this.btnEnterPublic.isEnabled = true;
			this.btnPrivateClose.gameObject.SetActive(true);
			this.lblPrivate.enabled = true;
			this.lblLeftAction.text = "Enter\nScaled";
			this.lblRightAction.text = "Enter\nUnscaled";
			return;
		}
		else
		{
			this.btnEnterPublic.isEnabled = (this.dungeon.map.MaxUsers > 1);
			this.btnPrivateClose.gameObject.SetActive(false);
			this.lblPrivate.enabled = false;
			this.lblLeftAction.text = "Enter\nPublic Dungeon";
			if (this.dungeon.map.MaxUsers == 1)
			{
				this.lblRightAction.text = "Enter\nSolo Dungeon";
				return;
			}
			if (PartyManager.IsInParty)
			{
				this.lblRightAction.text = "Enter Private\nParty Dungeon";
				return;
			}
			this.lblRightAction.text = "Enter\nPrivate Dungeon";
			return;
		}
	}

	// Token: 0x17000516 RID: 1302
	// (get) Token: 0x06003599 RID: 13721 RVA: 0x00178064 File Offset: 0x00176264
	// (set) Token: 0x0600359A RID: 13722 RVA: 0x0017806C File Offset: 0x0017626C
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
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x0600359B RID: 13723 RVA: 0x0017808F File Offset: 0x0017628F
	private void ClosePrivate(GameObject go)
	{
		this.mode = UIDungeonDetail.Mode.Default;
		this.UpdateDungeonButtons();
	}

	// Token: 0x0600359C RID: 13724 RVA: 0x0017809E File Offset: 0x0017629E
	private void CloseClick(GameObject go)
	{
		this.Hide();
	}

	// Token: 0x0600359D RID: 13725 RVA: 0x001780A6 File Offset: 0x001762A6
	public void Hide()
	{
		this.Visible = false;
	}

	// Token: 0x0600359E RID: 13726 RVA: 0x001780B0 File Offset: 0x001762B0
	private bool IsAvailable(DungeonData data)
	{
		return data.map.levelRestriction <= Entities.Instance.me.Level && data.map.powerRestriction <= Session.MyPlayerData.AverageItemPower && (data.map.upgradeRestriction <= -1 || Session.MyPlayerData.CheckBitFlag("iu0", (byte)data.map.upgradeRestriction)) && (data.map.questRestriction <= -1 || Session.MyPlayerData.GetQSValue(data.map.questRestriction) >= data.map.questValue);
	}

	// Token: 0x0600359F RID: 13727 RVA: 0x00178154 File Offset: 0x00176354
	private string GetRestrictionText()
	{
		if (this.dungeon.map.levelRestriction > Entities.Instance.me.Level)
		{
			return "You must reach Level " + this.dungeon.map.levelRestriction.ToString() + " to enter.";
		}
		if (this.dungeon.map.powerRestriction > Session.MyPlayerData.AverageItemPower)
		{
			return "Your average Power must be " + this.dungeon.map.powerRestriction.ToString() + "+ to enter.";
		}
		if (this.dungeon.map.upgradeRestriction > -1 && !Session.MyPlayerData.CheckBitFlag("iu0", (byte)this.dungeon.map.upgradeRestriction))
		{
			if (!(this.dungeon.map.RequirementText == ""))
			{
				return this.dungeon.map.RequirementText;
			}
			return "This area requires an upgrade to join.";
		}
		else
		{
			if (this.dungeon.map.questRestriction <= -1 || Session.MyPlayerData.GetQSValue(this.dungeon.map.questRestriction) >= this.dungeon.map.questValue)
			{
				return "";
			}
			if (!(this.dungeon.map.RequirementText == ""))
			{
				return this.dungeon.map.RequirementText;
			}
			return "You have not completed the quest requirements for this area.";
		}
	}

	// Token: 0x060035A0 RID: 13728 RVA: 0x001782C8 File Offset: 0x001764C8
	private bool CanEnter(bool isPublic)
	{
		if (this.dungeon.map.levelRestriction > Entities.Instance.me.Level)
		{
			MessageBox.Show("Level Requirement", this.GetRestrictionText(), null);
			return false;
		}
		if (this.dungeon.map.powerRestriction > Session.MyPlayerData.AverageItemPower)
		{
			MessageBox.Show("Power Requirement", this.GetRestrictionText(), null);
			return false;
		}
		if (this.dungeon.map.upgradeRestriction > -1 && !Session.MyPlayerData.CheckBitFlag("iu0", (byte)this.dungeon.map.upgradeRestriction))
		{
			MessageBox.Show("Upgrade Requirement", this.GetRestrictionText(), null);
			return false;
		}
		if (this.dungeon.map.questRestriction > -1 && Session.MyPlayerData.GetQSValue(this.dungeon.map.questRestriction) < this.dungeon.map.questValue)
		{
			MessageBox.Show("Quest Requirement", this.GetRestrictionText(), null);
			return false;
		}
		if (isPublic && PartyManager.IsInParty)
		{
			if (!PartyManager.IsLeader)
			{
				MessageBox.Show("Party Join", "The party leader must join the dungeon to enter as a party.", null);
				return false;
			}
			if (this.dungeon.map.MaxUsers < PartyManager.MemberCount)
			{
				MessageBox.Show("Party Too Big", "Your party is too large for this dungeon. Max size: " + this.dungeon.map.MaxUsers.ToString() + ".", null);
				return false;
			}
		}
		return true;
	}

	// Token: 0x060035A1 RID: 13729 RVA: 0x00178440 File Offset: 0x00176640
	private void EnterPublicClick(GameObject go)
	{
		bool isPrivate = this.mode == UIDungeonDetail.Mode.ChoosePrivate;
		if (PartyManager.IsLeader)
		{
			Confirmation.Show("Join as Party", "Your party will be asked to follow you into the dungeon. Continue?", delegate(bool b)
			{
				if (b)
				{
					this.TryEnter(isPrivate, true);
				}
			}, false, true, false);
			return;
		}
		this.TryEnter(isPrivate, true);
	}

	// Token: 0x060035A2 RID: 13730 RVA: 0x0017849C File Offset: 0x0017669C
	private void EnterPrivateClick(GameObject go)
	{
		if ((!PartyManager.IsInParty || PartyManager.IsLeader) && this.mode == UIDungeonDetail.Mode.Default && this.dungeon.map.IsScaling && !this.dungeon.map.IsSeasonal)
		{
			this.mode = UIDungeonDetail.Mode.ChoosePrivate;
			this.UpdateDungeonButtons();
			return;
		}
		this.TryEnter(true, false);
	}

	// Token: 0x060035A3 RID: 13731 RVA: 0x001784F9 File Offset: 0x001766F9
	private void TryEnter(bool isPrivateDungeon, bool enterScaled)
	{
		if (this.CanEnter(isPrivateDungeon))
		{
			Game.Instance.SendAreaJoinRequest(this.dungeon.map.ID, isPrivateDungeon, enterScaled);
			AudioManager.PlaySfx("sfx_engine_key");
		}
	}

	// Token: 0x0400336D RID: 13165
	private DungeonData dungeon;

	// Token: 0x0400336E RID: 13166
	public UILabel lblTitle;

	// Token: 0x0400336F RID: 13167
	public UILabel lblLevel;

	// Token: 0x04003370 RID: 13168
	public UILabel lblDesc;

	// Token: 0x04003371 RID: 13169
	public UILabel lblRequirement;

	// Token: 0x04003372 RID: 13170
	public UILabel lblPrivate;

	// Token: 0x04003373 RID: 13171
	public UIGrid grid;

	// Token: 0x04003374 RID: 13172
	public UITable table;

	// Token: 0x04003375 RID: 13173
	public GameObject itemGOprefab;

	// Token: 0x04003376 RID: 13174
	public UIButton btnEnterPublic;

	// Token: 0x04003377 RID: 13175
	public UIButton btnEnterPrivate;

	// Token: 0x04003378 RID: 13176
	public UIButton btnPrivateClose;

	// Token: 0x04003379 RID: 13177
	public UIButton btnClose;

	// Token: 0x0400337A RID: 13178
	public UILabel lblLeftAction;

	// Token: 0x0400337B RID: 13179
	public UILabel lblRightAction;

	// Token: 0x0400337C RID: 13180
	private Transform container;

	// Token: 0x0400337D RID: 13181
	private List<UIDungeonLootItem> itemGOs;

	// Token: 0x0400337E RID: 13182
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x0400337F RID: 13183
	private UIDungeonDetail.Mode mode;

	// Token: 0x04003380 RID: 13184
	private bool visible = true;

	// Token: 0x02000DF4 RID: 3572
	private enum Mode
	{
		// Token: 0x04005307 RID: 21255
		Default,
		// Token: 0x04005308 RID: 21256
		ChoosePrivate
	}
}
