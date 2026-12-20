using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Assets.Scripts.Game;
using StatCurves;
using UnityEngine;

// Token: 0x0200074F RID: 1871
public class UIGuild : UIMenuWindow
{
	// Token: 0x060035FA RID: 13818 RVA: 0x0017A924 File Offset: 0x00178B24
	public void UpdateMotdCharacterCount()
	{
		this.MotdCharacterCount.text = this.motd.text.Length.ToString() + "/300";
	}

	// Token: 0x060035FB RID: 13819 RVA: 0x0017A95E File Offset: 0x00178B5E
	public static void Toggle()
	{
		if (UIGuild.instance == null)
		{
			UIGuild.Show();
			return;
		}
		UIGuild.instance.Close();
	}

	// Token: 0x060035FC RID: 13820 RVA: 0x0017A980 File Offset: 0x00178B80
	public static void Show()
	{
		if (!UIGuild.CheckAccess())
		{
			return;
		}
		if (UIGuild.instance == null)
		{
			UIGuild.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UIGuild"), UIManager.Instance.transform).GetComponent<UIGuild>();
			UIGuild.instance.Init();
		}
	}

	// Token: 0x060035FD RID: 13821 RVA: 0x0017A9D0 File Offset: 0x00178BD0
	private static bool CheckAccess()
	{
		if (Session.MyPlayerData.IsInGuild)
		{
			return true;
		}
		bool flag = Session.MyPlayerData.GetGameParam("Guilds") == "Guardian" && !Session.MyPlayerData.IsGuardian();
		bool flag2 = Entities.Instance.me.Level < 10;
		if (!flag && !flag2)
		{
			return true;
		}
		if (flag2 && flag)
		{
			MessageBox.Show("Create Guild", "You must reach Level " + 10.ToString() + " and become a Guardian to create a Guild. You may join a guild at any time.", null);
		}
		else if (flag2)
		{
			MessageBox.Show("Create Guild", "You must reach Level " + 10.ToString() + " to create a Guild. You may join a guild at any time.", null);
		}
		else
		{
			Confirmation.Show("Guardian Required", "You must be a Guardian to create a Guild. Go to the shop?", delegate(bool confirm)
			{
				if (confirm)
				{
					UIIAPStore.Show(false);
				}
			}, false, true, false);
		}
		return false;
	}

	// Token: 0x060035FE RID: 13822 RVA: 0x0017AABC File Offset: 0x00178CBC
	private void UpdateLevelAndXpUI()
	{
		Guild guild = Session.MyPlayerData.Guild;
		if (guild == null)
		{
			return;
		}
		guild.XpForCurrentLevel = Levels.GetXPToGuildLevel(guild.Level - 1, Session.MyPlayerData.LevelCap, guild.guildMembers.Count);
		guild.XpToNextLevel = Levels.GetXPToGuildLevel(guild.Level, Session.MyPlayerData.LevelCap, guild.guildMembers.Count);
		long num = guild.TotalXP - guild.XpForCurrentLevel;
		long num2 = guild.XpToNextLevel - guild.XpForCurrentLevel;
		if (num < 0L)
		{
			return;
		}
		this.guildLevelLabel.text = "Guild lvl. " + guild.Level.ToString();
		if (guild.Level >= Session.MyPlayerData.LevelCap)
		{
			this.guildXpProgressLabel.text = "XP: MAX";
			this.guildXpProgressSlider.value = 1f;
		}
		else
		{
			this.guildXpProgressLabel.text = string.Concat(new string[]
			{
				"( ",
				num.ToString("N0"),
				" / ",
				num2.ToString("N0"),
				" )"
			});
			this.guildXpProgressSlider.value = (float)num / (float)num2;
		}
		this.guildTaxRateLabel.text = guild.TaxRate.ToString() + "%";
		this.powerShopGuildGoldLabel.text = guild.Gold.ToString("N0");
		this.infoScreenGoldLabel.text = guild.Gold.ToString("N0");
	}

	// Token: 0x060035FF RID: 13823 RVA: 0x0017AC54 File Offset: 0x00178E54
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnSummon.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSummonClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnCreateGuild.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnCreateGuildClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnGuildInfo.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnGuildInfoClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnGuildUpdateInfo.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnGuildUpdateInfoPanelClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnLeave.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnGuildLeaveClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnGuildNameChange.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnGuildNameChangeClick));
		UIEventListener uieventListener7 = UIEventListener.Get(this.btnGuildTagChange.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnGuildTagChangeClick));
		UIEventListener uieventListener8 = UIEventListener.Get(this.btnMOTDChange.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.UpdateMOTD));
		UIEventListener uieventListener9 = UIEventListener.Get(this.btnGoToGuildPowerStore.gameObject);
		uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.ShowMemberShop));
		UIEventListener uieventListener10 = UIEventListener.Get(this.btnMoreInfo.gameObject);
		uieventListener10.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener10.onClick, new UIEventListener.VoidDelegate(this.OnGuildInfoClick));
		UIEventListener uieventListener11 = UIEventListener.Get(this.btnGoToGuildLeaderboards.gameObject);
		uieventListener11.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener11.onClick, new UIEventListener.VoidDelegate(this.GotoGuildLeaderboards));
		UIEventListener uieventListener12 = UIEventListener.Get(this.TaxLabelSprite);
		uieventListener12.onTooltip = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener12.onTooltip, new UIEventListener.BoolDelegate(this.TaxLabelOnToolTip));
		UIEventListener uieventListener13 = UIEventListener.Get(this.guildXpProgressLabel.gameObject);
		uieventListener13.onTooltip = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener13.onTooltip, new UIEventListener.BoolDelegate(this.XpProgressLabelOnToolTip));
		this.container = this.itemGOprefab.transform.parent;
		this.shopItemContainer = this.shopItemPrefab.transform.parent;
		this.leaderboardItemContainer = this.leaderboardItemPrefab.transform.parent;
		this.shopItemPrefab.SetActive(false);
		this.shopItemCategoryPrefab.SetActive(false);
		this.leaderboardItemPrefab.SetActive(false);
		this.itemGOs = new List<UIInventoryGuildMember>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		this.guildName.onValidate = new UIInput.OnValidate(this.InputGuildNameValidate);
		this.guildTag.onValidate = new UIInput.OnValidate(this.InputGuildTagValidate);
		if (Session.MyPlayerData.IsInGuild)
		{
			this.btnGuildUpdateInfo.gameObject.SetActive(Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader);
			this.UpdateLevelAndXpUI();
		}
		this.newGuildName.onValidate = new UIInput.OnValidate(this.InputGuildNameValidate);
		this.newGuildTag.onValidate = new UIInput.OnValidate(this.InputGuildTagValidate);
		this.detail.gameObject.SetActive(false);
		this.detail.Refresh += this.refresh;
		this.CreateGuildContainer.SetActive(!Session.MyPlayerData.IsInGuild);
		this.GuildContainer.SetActive(Session.MyPlayerData.IsInGuild);
		this.GuildUpdateInfoContainer.SetActive(false);
		this.PowerShopPage.SetActive(false);
		this.LeaderboardPage.SetActive(false);
		this.BuyConfirmationWindow.SetActive(false);
		this.NotEnoughGoldWindow.SetActive(false);
		this.EditTaxWindow.SetActive(false);
		if (PlayerPrefs.HasKey("CurrentServer"))
		{
			string @string = PlayerPrefs.GetString("CurrentServer");
			if (!string.IsNullOrEmpty(@string))
			{
				this.ServerStatus.text = "Your server - " + @string;
			}
		}
		if (Session.MyPlayerData.IsInGuild)
		{
			Game.Instance.SendGuildUpdateRequest();
			if (Session.MyPlayerData.Guild.MyGuildRole != GuildRole.Leader)
			{
				this.EditTaxButton.SetActive(false);
			}
		}
		this.refresh();
	}

	// Token: 0x06003600 RID: 13824 RVA: 0x0017B10C File Offset: 0x0017930C
	private void OnEnable()
	{
		Session.MyPlayerData.GuildsUpdated += this.UpdateGuild;
		Session.MyPlayerData.GuildNameChanged += this.GuildNameChanged;
		Session.MyPlayerData.GuildTagChanged += this.GuildTagChanged;
	}

	// Token: 0x06003601 RID: 13825 RVA: 0x0017B15C File Offset: 0x0017935C
	private void OnDisable()
	{
		Session.MyPlayerData.GuildsUpdated -= this.UpdateGuild;
		Session.MyPlayerData.GuildNameChanged -= this.GuildNameChanged;
		Session.MyPlayerData.GuildTagChanged -= this.GuildTagChanged;
	}

	// Token: 0x06003602 RID: 13826 RVA: 0x0017B1AB File Offset: 0x001793AB
	public void UpdateGuild(bool _)
	{
		this.refresh();
	}

	// Token: 0x06003603 RID: 13827 RVA: 0x0017B1B3 File Offset: 0x001793B3
	protected override void Resume()
	{
		base.Resume();
		this.refresh();
	}

	// Token: 0x06003604 RID: 13828 RVA: 0x0017B1C4 File Offset: 0x001793C4
	public void refresh()
	{
		this.CreateGuildContainer.SetActive(!Session.MyPlayerData.IsInGuild);
		this.MainPage.SetActive(Session.MyPlayerData.IsInGuild && this.pageState == UIGuild.PageState.main);
		this.GuildInfoContainer.SetActive(false);
		this.GuildUpdateInfoContainer.SetActive(false);
		this.UpdateLevelAndXpUI();
		this.UpdateMotdCharacterCount();
		if (!Session.MyPlayerData.IsInGuild)
		{
			return;
		}
		this.guildHeaderName.text = (this.guildShopHeaderName.text = (this.guildLeaderboardHeaderName.text = Session.MyPlayerData.Guild.name));
		this.updateGuildPageGuildName.text = Session.MyPlayerData.Guild.name + "\n[" + Session.MyPlayerData.Guild.tag + "]";
		this.powerShopGuildGoldLabel.text = Session.MyPlayerData.Guild.Gold.ToString("N0");
		this.infoScreenGoldLabel.text = Session.MyPlayerData.Guild.Gold.ToString("N0");
		this.MOTDUpdated(Session.MyPlayerData.Guild.MOTD);
		this.motd.enabled = (Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader);
		this.motdTextBox.enabled = (Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader);
		this.btnMOTDChange.gameObject.SetActive(Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader);
		foreach (UIInventoryGuildMember uiinventoryGuildMember in this.itemGOs)
		{
			uiinventoryGuildMember.Clicked -= this.OnGuildMemberClicked;
			uiinventoryGuildMember.gameObject.transform.SetAsLastSibling();
			this.itemGOpool.Release(uiinventoryGuildMember.gameObject);
		}
		this.itemGOs.Clear();
		foreach (GuildMember guildMemberData in (from x in Session.MyPlayerData.Guild.guildMembers.Values
		orderby x.ServerID < 0, (int)x.GuildRole descending, x.Name
		select x).ToList<GuildMember>())
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIInventoryGuildMember component = gameObject.GetComponent<UIInventoryGuildMember>();
			component.Init(guildMemberData);
			component.Clicked += this.OnGuildMemberClicked;
			this.itemGOs.Add(component);
		}
		this.grid.Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		if (this.pageState == UIGuild.PageState.leaderboard)
		{
			this.GotoGuildLeaderboards(null);
		}
	}

	// Token: 0x06003605 RID: 13829 RVA: 0x0017B524 File Offset: 0x00179724
	private void OnGuildMemberClicked(UIItem si)
	{
		if (this.selected != null)
		{
			this.selected.Selected = false;
		}
		this.selectFriend(si as UIInventoryGuildMember);
	}

	// Token: 0x06003606 RID: 13830 RVA: 0x0017B54C File Offset: 0x0017974C
	private void selectFriend(UIInventoryGuildMember guildMember)
	{
		this.selected = guildMember;
		this.selected.Selected = true;
		this.detail.gameObject.SetActive(guildMember.guildMember != Session.MyPlayerData.Guild.Me());
		this.detail.Init(guildMember.guildMember);
		guildMember.Selected = true;
	}

	// Token: 0x06003607 RID: 13831 RVA: 0x0017B5AE File Offset: 0x001797AE
	public void OnSummonClick(GameObject go)
	{
		UISummonWord.Show();
	}

	// Token: 0x06003608 RID: 13832 RVA: 0x0017B5B8 File Offset: 0x001797B8
	public void OnCreateGuildClick(GameObject go)
	{
		ChatFilter chatFilter = new ChatFilter();
		ChatFilteredMessage chatFilteredMessage = chatFilter.ProfanityCheck(this.guildName.value, false);
		ChatFilteredMessage chatFilteredMessage2 = chatFilter.ProfanityCheck(this.guildTag.value, false);
		if (chatFilteredMessage.code > 0)
		{
			MessageBox.Show("Invalid Input", "Guild name is not allowed!", null);
			return;
		}
		if (this.guildName.value.Length < 3)
		{
			MessageBox.Show("Invalid Input", "Guild name is too short!", null);
			return;
		}
		if (this.guildName.value.Length > 30)
		{
			MessageBox.Show("Invalid Input", "Guild name is too long! (30 characters or less)", null);
			return;
		}
		if (chatFilteredMessage2.code > 0)
		{
			MessageBox.Show("Invalid Input", "Guild tag is not allowed!", null);
			return;
		}
		if (this.guildTag.value.Length < 3)
		{
			MessageBox.Show("Invalid Input", "Guild tag is too short! (Must be 3-5 characters)", null);
			return;
		}
		if (this.guildTag.value.Length > 5)
		{
			MessageBox.Show("Invalid Input", "Guild tag is too long! (Must be 3-5 characters)", null);
			return;
		}
		Game.Instance.SendCreateGuildRequest(this.guildName.value, this.guildTag.value);
	}

	// Token: 0x06003609 RID: 13833 RVA: 0x0017B6D4 File Offset: 0x001798D4
	private void OnGuildInfoClick(GameObject go)
	{
		this.guildInfoName.text = Session.MyPlayerData.Guild.name;
		GuildMember guildLeader = Session.MyPlayerData.Guild.GetGuildLeader();
		this.guildInfo.spacingY = 5;
		this.guildInfo.text = "Created By: " + ((guildLeader != null) ? guildLeader.Name : "") + "\n";
		UILabel uilabel = this.guildInfo;
		uilabel.text = uilabel.text + "Guild Tag: " + Session.MyPlayerData.Guild.tag + "\n";
		UILabel uilabel2 = this.guildInfo;
		uilabel2.text += string.Format("Guild Members: {0}/{1}", Session.MyPlayerData.Guild.guildMembers.Count, Session.MyPlayerData.Guild.memberLimit);
		this.GuildInfoContainer.SetActive(true);
		this.CreateGuildContainer.SetActive(false);
		this.GuildContainer.SetActive(false);
		this.GuildUpdateInfoContainer.SetActive(false);
		bool flag = Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader;
		if (!flag)
		{
			this.MotdCharacterCount.gameObject.SetActive(false);
		}
		bool flag2 = flag && Session.MyPlayerData.Guild.guildMembers.Count == 1;
		this.LeaveText.text = (flag2 ? "Disband Guild" : "Leave Guild");
	}

	// Token: 0x0600360A RID: 13834 RVA: 0x0017B84C File Offset: 0x00179A4C
	private void OnGuildLeaveClick(GameObject go)
	{
		if (Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader && Session.MyPlayerData.Guild.guildMembers.Count > 1)
		{
			MessageBox.Show("Cannot Leave", "You cannot leave the guild as a Leader. Promote someone else to Leader, or remove all members to disband the guild.", null);
			return;
		}
		if (Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader && Session.MyPlayerData.Guild.guildMembers.Count == 1)
		{
			Confirmation.Show("Delete Guild", "This will permanently delete the guild. This cannot be undone. Are you sure?", delegate(bool b)
			{
				if (b)
				{
					Game.Instance.SendLeaveGuildRequest();
					Session.MyPlayerData.Guild = null;
					this.Close();
				}
			}, false, true, false);
			return;
		}
		Confirmation.Show("Leave Guild", "Are you sure you want to leave the guild?", delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendLeaveGuildRequest();
				Session.MyPlayerData.Guild = null;
				this.Close();
			}
		}, false, true, false);
	}

	// Token: 0x0600360B RID: 13835 RVA: 0x0017B8FC File Offset: 0x00179AFC
	private void OnGuildNameChangeClick(GameObject go)
	{
		if (Session.MyPlayerData.Guild.name == this.newGuildName.value)
		{
			MessageBox.Show("Guild Name is Invalid", "New name and current name of the guild are the same.", null);
			return;
		}
		if (new ChatFilter().ProfanityCheck(this.newGuildName.value, false).code > 0)
		{
			MessageBox.Show("Invalid Input", "Guild name is not allowed!", null);
			return;
		}
		if (this.newGuildName.value.Length < 3)
		{
			MessageBox.Show("Invalid Input", "Guild name is too short!", null);
			return;
		}
		if (this.newGuildName.value.Length > 30)
		{
			MessageBox.Show("Invalid Input", "Guild name is too long! (30 characters or less)", null);
			return;
		}
		Game.Instance.SendGuildChangeNameRequest(this.newGuildName.value, Session.MyPlayerData.Guild.guildID);
	}

	// Token: 0x0600360C RID: 13836 RVA: 0x0017B9D8 File Offset: 0x00179BD8
	private void OnGuildTagChangeClick(GameObject go)
	{
		if (Session.MyPlayerData.Guild.tag == this.newGuildTag.value)
		{
			MessageBox.Show("Guild Tag is Invalid", "New tag and current tag of the guild are the same.", null);
			return;
		}
		if (new ChatFilter().ProfanityCheck(this.newGuildTag.value, false).code > 0)
		{
			MessageBox.Show("Invalid Input", "Guild tag is not allowed!", null);
			return;
		}
		if (this.newGuildTag.value.Length < 3)
		{
			MessageBox.Show("Invalid Input", "Guild tag is too short! (Must be 3-5 characters)", null);
			return;
		}
		if (this.newGuildTag.value.Length > 5)
		{
			MessageBox.Show("Invalid Input", "Guild tag is too long! (Must be 3-5 characters)", null);
			return;
		}
		Game.Instance.SendGuildChangeTagRequest(this.newGuildTag.value, Session.MyPlayerData.Guild.guildID);
	}

	// Token: 0x0600360D RID: 13837 RVA: 0x0017BAB2 File Offset: 0x00179CB2
	private void OnGuildUpdateInfoPanelClick(GameObject go)
	{
		this.GuildInfoContainer.SetActive(false);
		this.CreateGuildContainer.SetActive(false);
		this.GuildContainer.SetActive(false);
		this.GuildUpdateInfoContainer.SetActive(true);
	}

	// Token: 0x0600360E RID: 13838 RVA: 0x0017BAE4 File Offset: 0x00179CE4
	public override void OnBackClick(GameObject go)
	{
		this.BuyConfirmationWindow.SetActive(false);
		this.NotEnoughGoldWindow.SetActive(false);
		if (this.GuildInfoContainer.activeSelf)
		{
			this.GuildInfoContainer.SetActive(false);
			this.GuildUpdateInfoContainer.SetActive(false);
			this.GuildContainer.SetActive(Session.MyPlayerData.IsInGuild);
			this.CreateGuildContainer.SetActive(!Session.MyPlayerData.IsInGuild);
			return;
		}
		if (this.GuildUpdateInfoContainer.activeSelf)
		{
			this.GuildInfoContainer.SetActive(true);
			this.GuildUpdateInfoContainer.SetActive(false);
			this.GuildContainer.SetActive(false);
			this.CreateGuildContainer.SetActive(false);
			return;
		}
		if (this.PowerShopPage.activeSelf)
		{
			this.GuildContainer.SetActive(true);
			this.PowerShopPage.SetActive(false);
			return;
		}
		if (this.LeaderboardPage.activeSelf)
		{
			this.GuildContainer.SetActive(true);
			this.LeaderboardPage.SetActive(false);
			return;
		}
		base.OnBackClick(go);
	}

	// Token: 0x0600360F RID: 13839 RVA: 0x0017BBED File Offset: 0x00179DED
	private char InputGuildNameValidate(string text, int charIndex, char addedChar)
	{
		if (Regex.IsMatch(text + addedChar.ToString(), "^([A-Za-z]+[ '-]?)+$"))
		{
			return addedChar;
		}
		return '\0';
	}

	// Token: 0x06003610 RID: 13840 RVA: 0x0017BC0B File Offset: 0x00179E0B
	private char InputGuildTagValidate(string text, int charIndex, char addedChar)
	{
		if (Regex.IsMatch(text + addedChar.ToString(), "^[A-Za-z]+$"))
		{
			return addedChar;
		}
		return '\0';
	}

	// Token: 0x06003611 RID: 13841 RVA: 0x0017BC2C File Offset: 0x00179E2C
	public void GuildNameChanged(string name)
	{
		UILabel uilabel = this.guildHeaderName;
		this.guildShopHeaderName.text = name;
		uilabel.text = name;
		this.updateGuildPageGuildName.text = name + "\n[" + Session.MyPlayerData.Guild.tag + "]";
		this.newGuildName.value = "";
		this.newGuildName.value = "";
		this.guildInfoName.text = name;
		GuildMember guildLeader = Session.MyPlayerData.Guild.GetGuildLeader();
		this.guildInfo.text = "Created By: " + ((guildLeader != null) ? guildLeader.Name : "") + "\n";
		UILabel uilabel2 = this.guildInfo;
		uilabel2.text = uilabel2.text + "Guild Tag: " + Session.MyPlayerData.Guild.tag + "\n";
		UILabel uilabel3 = this.guildInfo;
		uilabel3.text += string.Format("Guild Members: {0}/{1}", Session.MyPlayerData.Guild.guildMembers.Count, Session.MyPlayerData.Guild.memberLimit);
	}

	// Token: 0x06003612 RID: 13842 RVA: 0x0017BD60 File Offset: 0x00179F60
	public void GuildTagChanged(string tag)
	{
		this.updateGuildPageGuildName.text = Session.MyPlayerData.Guild.name + "\n[" + tag + "]";
		this.newGuildTag.value = "";
		GuildMember guildLeader = Session.MyPlayerData.Guild.GetGuildLeader();
		this.guildInfo.text = "Created By: " + ((guildLeader != null) ? guildLeader.Name : "") + "\n";
		UILabel uilabel = this.guildInfo;
		uilabel.text = uilabel.text + "Guild Tag: " + tag + "\n";
		UILabel uilabel2 = this.guildInfo;
		uilabel2.text += string.Format("Guild Members: {0}/{1}", Session.MyPlayerData.Guild.guildMembers.Count, Session.MyPlayerData.Guild.memberLimit);
	}

	// Token: 0x06003613 RID: 13843 RVA: 0x0017BE4F File Offset: 0x0017A04F
	public void MOTDUpdated(string motd)
	{
		this.motd.value = motd;
	}

	// Token: 0x06003614 RID: 13844 RVA: 0x0017BE60 File Offset: 0x0017A060
	public void UpdateMOTD(GameObject go)
	{
		if (Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader)
		{
			if (new ChatFilter().ProfanityCheck(this.motd.value, false).code > 0)
			{
				MessageBox.Show("Invalid Input", "MOTD is not allowed!", null);
				return;
			}
			if (this.motd.value.Length > 300)
			{
				MessageBox.Show("Invalid Input", "Guild MOTD is too long! (300 characters or less)", null);
			}
			Game.Instance.SendGuildMOTDUpdate(this.motd.value, Session.MyPlayerData.Guild.guildID);
		}
	}

	// Token: 0x06003615 RID: 13845 RVA: 0x0017BEF9 File Offset: 0x0017A0F9
	public void ShowMainPage(GameObject go)
	{
		this.pageState = UIGuild.PageState.main;
		this.MainPage.SetActive(true);
		this.PowerShopPage.SetActive(false);
	}

	// Token: 0x06003616 RID: 13846 RVA: 0x0017BF1A File Offset: 0x0017A11A
	public void EditTaxButtonClicked()
	{
		this.EditTaxWindow.SetActive(true);
		this.EditTaxInput.text = Session.MyPlayerData.Guild.TaxRate.ToString();
	}

	// Token: 0x06003617 RID: 13847 RVA: 0x0017BF48 File Offset: 0x0017A148
	public void CloseEditTaxWindow()
	{
		this.EditTaxWindow.SetActive(false);
		if (this.taxRateChanged)
		{
			RequestUpdateGuildTax r = new RequestUpdateGuildTax(Session.MyPlayerData.Guild.TaxRate, Entities.Instance.me.guildID);
			Game.Instance.aec.sendRequest(r);
		}
	}

	// Token: 0x06003618 RID: 13848 RVA: 0x0017BFA0 File Offset: 0x0017A1A0
	public void TaxInputValueChanged()
	{
		int num;
		if (int.TryParse(this.EditTaxInput.value, out num))
		{
			if (num < 0)
			{
				this.EditTaxInput.value = "0";
				num = 0;
			}
			if (num > 50)
			{
				this.EditTaxInput.value = "50";
				num = 50;
			}
			if (num != Session.MyPlayerData.Guild.TaxRate && num >= 0 && num <= 100)
			{
				Session.MyPlayerData.Guild.TaxRate = num;
				this.guildTaxRateLabel.text = num.ToString() + "%";
				this.taxRateChanged = true;
			}
		}
	}

	// Token: 0x06003619 RID: 13849 RVA: 0x0017C03D File Offset: 0x0017A23D
	public void ShowMemberShop(GameObject go)
	{
		if (Shops.Get(569, ShopType.Shop) != null)
		{
			this.LoadMemberShop();
			return;
		}
		Game.Instance.SendShopLoadRequest(569, ShopType.Shop);
		Game.Instance.ShopLoaded += this.ShopDataLoaded;
	}

	// Token: 0x0600361A RID: 13850 RVA: 0x0017C079 File Offset: 0x0017A279
	public void ShopDataLoaded(Shop shop, string message)
	{
		if (shop != null && shop.ID == 569)
		{
			Game.Instance.ShopLoaded -= this.ShopDataLoaded;
			this.LoadMemberShop();
		}
	}

	// Token: 0x0600361B RID: 13851 RVA: 0x0017C0A8 File Offset: 0x0017A2A8
	public void LoadMemberShop()
	{
		this.pageState = UIGuild.PageState.shop;
		this.MainPage.SetActive(false);
		this.PowerShopPage.SetActive(true);
		if (UIGuild.tsLastGuildReload > System.Environment.TickCount || UIGuild.tsLastGuildReload < System.Environment.TickCount - 30000)
		{
			Game.Instance.aec.sendRequest(new RequestGuildInfo(Entities.Instance.me.guildID));
			UIGuild.tsLastGuildReload = System.Environment.TickCount;
		}
		Shop shop = Shops.Get(569, ShopType.Shop);
		if (shop != null && this.shopItemGameObjects.Count == 0)
		{
			this.addGuildPowerCategory("XP", shop, UIGuildShopItem.GuildPowerCategory.Xp, "");
			this.addGuildPowerCategory("ARMOR", shop, UIGuildShopItem.GuildPowerCategory.Armor, "");
			this.addGuildPowerCategory("ATK", shop, UIGuildShopItem.GuildPowerCategory.Attack, "Attack");
		}
		this.shopTable.Reposition();
		this.shopItemContainer.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x0600361C RID: 13852 RVA: 0x0017C194 File Offset: 0x0017A394
	private void addGuildPowerCategory(string title, Shop powerShop, UIGuildShopItem.GuildPowerCategory guildPowerCategory, string secondarySearchTerm = "")
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.shopItemCategoryPrefab);
		GuildPowerDropdown component = gameObject.GetComponent<GuildPowerDropdown>();
		component.lblTitle.text = title;
		gameObject.transform.SetParent(this.shopItemContainer, false);
		gameObject.SetActive(true);
		this.addGuildPowerItemToCategory(title, component, powerShop, guildPowerCategory, secondarySearchTerm);
	}

	// Token: 0x0600361D RID: 13853 RVA: 0x0017C1E4 File Offset: 0x0017A3E4
	private void addGuildPowerItemToCategory(string searchString, GuildPowerDropdown guildPowerDropdown, Shop powerShop, UIGuildShopItem.GuildPowerCategory guildPowerCategory, string secondarySearchTerm = "")
	{
		foreach (Item item in powerShop.Items)
		{
			if (item.Name.Contains(searchString, StringComparison.InvariantCultureIgnoreCase) || (secondarySearchTerm.Length > 0 && item.Name.Contains(secondarySearchTerm, StringComparison.InvariantCultureIgnoreCase)))
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.shopItemPrefab);
				UIGuildShopItem component = gameObject.GetComponent<UIGuildShopItem>();
				component.Init(item, Session.MyPlayerData.Guild.Level, item.GuildLevel, guildPowerCategory);
				component.uiGuild = this;
				gameObject.transform.SetParent(this.shopItemContainer, false);
				gameObject.SetActive(true);
				this.shopItemGameObjects.Add(gameObject);
				this.shopListItems.Add(component);
				if (Session.MyPlayerData.Guild.MyGuildRole != GuildRole.Leader && Session.MyPlayerData.Guild.MyGuildRole != GuildRole.Officer)
				{
					component.BuyButtonObject.SetActive(false);
					component.Lock.SetActive(false);
					component.LevelRequiredLabel.gameObject.SetActive(false);
				}
				guildPowerDropdown.Contents.Add(gameObject);
			}
		}
	}

	// Token: 0x0600361E RID: 13854 RVA: 0x0017C334 File Offset: 0x0017A534
	public void TaxLabelOnToolTip(GameObject go, bool state)
	{
		Tooltip.ShowAtMousePosition("This % of gold gained" + System.Environment.NewLine + "goes towards guild funds.", UIWidget.Pivot.Bottom, new Color?(Color.black));
	}

	// Token: 0x0600361F RID: 13855 RVA: 0x0017C35A File Offset: 0x0017A55A
	public void XpProgressLabelOnToolTip(GameObject go, bool state)
	{
		Tooltip.ShowAtMousePosition("All XP gained by members contributes" + System.Environment.NewLine + "towards the Guild Level", UIWidget.Pivot.Bottom, new Color?(Color.black));
	}

	// Token: 0x06003620 RID: 13856 RVA: 0x0017C380 File Offset: 0x0017A580
	private void clearLeaderBoardObjects()
	{
		foreach (GameObject obj in this.leaderboardItemGameObjects)
		{
			UnityEngine.Object.Destroy(obj);
		}
		this.leaderboardItemGameObjects.Clear();
		this.leaderboardListItems.Clear();
	}

	// Token: 0x06003621 RID: 13857 RVA: 0x0017C3E8 File Offset: 0x0017A5E8
	public void GotoGuildLeaderboards(GameObject go)
	{
		if ((DateTime.UtcNow - this.tsLastLeaderboardRefresh).TotalMinutes > 10.0)
		{
			Game.Instance.aec.sendRequest(new RequestGuildLeaderboardEntries());
			this.tsLastLeaderboardRefresh = DateTime.UtcNow;
		}
		if (Guild.GuildLeaderboardEntries == null)
		{
			Debug.LogError("Guild leaderboard entries not received.");
			return;
		}
		this.pageState = UIGuild.PageState.leaderboard;
		this.MainPage.SetActive(false);
		this.LeaderboardPage.SetActive(true);
		this.clearLeaderBoardObjects();
		if (this.leaderboardItemGameObjects.Count == 0)
		{
			UIGuildLeaderboardItem component = this.thisGuildLeaderboardItem.GetComponent<UIGuildLeaderboardItem>();
			Guild guild = Session.MyPlayerData.Guild;
			component.Init(new GuildLeaderboardEntry
			{
				Name = guild.name,
				XP = guild.MonthlyXP
			}, 0);
			int num = 0;
			foreach (GuildLeaderboardEntry guildLeaderboardEntry in Guild.GuildLeaderboardEntries)
			{
				num++;
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.leaderboardItemPrefab);
				UIGuildLeaderboardItem component2 = gameObject.GetComponent<UIGuildLeaderboardItem>();
				component2.Init(guildLeaderboardEntry, num);
				gameObject.transform.SetParent(this.leaderboardItemContainer, false);
				gameObject.SetActive(true);
				this.leaderboardItemGameObjects.Add(gameObject);
				this.leaderboardListItems.Add(component2);
			}
		}
		base.StartCoroutine(this.repositionLeaderboardGridRoutine());
	}

	// Token: 0x06003622 RID: 13858 RVA: 0x0017C564 File Offset: 0x0017A764
	private IEnumerator repositionLeaderboardGridRoutine()
	{
		this.leaderboardGrid.Reposition();
		this.leaderboardItemContainer.parent.GetComponent<UIScrollView>().ResetPosition();
		yield return null;
		this.leaderboardGrid.Reposition();
		this.leaderboardItemContainer.parent.GetComponent<UIScrollView>().ResetPosition();
		yield break;
	}

	// Token: 0x06003623 RID: 13859 RVA: 0x0017C574 File Offset: 0x0017A774
	public void ShowBuyConfirmation(Item item)
	{
		bool flag = false;
		SpellTemplate baseSpell = SpellTemplates.GetBaseSpell(item.SpellID);
		foreach (Effect effect in Entities.Instance.me.effects)
		{
			foreach (SpellAction spellAction in baseSpell.baseActions)
			{
				using (List<SpellEffect>.Enumerator enumerator3 = spellAction.spellEffects.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.effectID == effect.template.ID)
						{
							flag = true;
						}
					}
				}
			}
		}
		this.itemToBePurchased = item;
		if (Session.MyPlayerData.Guild.Gold < (long)this.itemToBePurchased.Cost)
		{
			this.NotEnoughGoldWindow.SetActive(true);
			return;
		}
		this.BuyConfirmationWindow.SetActive(true);
		this.selectBuyConfirmationCategoryIcon();
		if (flag)
		{
			this.buyConfirmationItemNameLabel.text = "Refresh " + item.Name + "?";
		}
		else
		{
			this.buyConfirmationItemNameLabel.text = item.Name;
		}
		this.buyConfirmationDescriptionLabel.text = item.GetDescriptionForGuildPowerConfirmation() + System.Environment.NewLine + System.Environment.NewLine + item.GetDescriptionForGuildPower().Trim();
		this.buyConfirmationCostLabel.text = item.Cost.ToString();
	}

	// Token: 0x06003624 RID: 13860 RVA: 0x0017C720 File Offset: 0x0017A920
	private void selectBuyConfirmationCategoryIcon()
	{
		this.BuyConfirmationArmorIcon.SetActive(false);
		this.BuyConfirmationAttackIcon.SetActive(false);
		this.BuyConfirmationGoldIcon.SetActive(false);
		this.BuyConfirmationXpIcon.SetActive(false);
		switch (UIGuild.ClickedItemPowerCategory)
		{
		case UIGuildShopItem.GuildPowerCategory.Armor:
			this.BuyConfirmationArmorIcon.SetActive(true);
			return;
		case UIGuildShopItem.GuildPowerCategory.Xp:
			this.BuyConfirmationXpIcon.SetActive(true);
			return;
		case UIGuildShopItem.GuildPowerCategory.Gold:
			this.BuyConfirmationGoldIcon.SetActive(true);
			return;
		case UIGuildShopItem.GuildPowerCategory.Attack:
			this.BuyConfirmationAttackIcon.SetActive(true);
			return;
		default:
			return;
		}
	}

	// Token: 0x06003625 RID: 13861 RVA: 0x0017C7AD File Offset: 0x0017A9AD
	public void CloseBuyConfirmation()
	{
		this.BuyConfirmationWindow.SetActive(false);
	}

	// Token: 0x06003626 RID: 13862 RVA: 0x0017C7BB File Offset: 0x0017A9BB
	public void CloseNotEnoughGoldWindow()
	{
		this.NotEnoughGoldWindow.SetActive(false);
	}

	// Token: 0x06003627 RID: 13863 RVA: 0x0017C7CC File Offset: 0x0017A9CC
	public void PurchaseConfirmed()
	{
		this.CloseBuyConfirmation();
		if (Session.MyPlayerData.Guild.Gold >= (long)this.itemToBePurchased.Cost)
		{
			this.powerShopGuildGoldLabel.text = Session.MyPlayerData.Guild.Gold.ToString("N0");
			RequestGuildBuyPower requestGuildBuyPower = new RequestGuildBuyPower();
			requestGuildBuyPower.GuildID = Entities.Instance.me.guildID;
			requestGuildBuyPower.ItemID = this.itemToBePurchased.ID;
			Game.Instance.aec.sendRequest(requestGuildBuyPower);
		}
	}

	// Token: 0x040033D0 RID: 13264
	public UIButton btnSummon;

	// Token: 0x040033D1 RID: 13265
	public UIButton btnCreateGuild;

	// Token: 0x040033D2 RID: 13266
	public UIButton btnGuildInfo;

	// Token: 0x040033D3 RID: 13267
	public UIButton btnGuildUpdateInfo;

	// Token: 0x040033D4 RID: 13268
	public UIButton btnLeave;

	// Token: 0x040033D5 RID: 13269
	public UIButton btnGuildNameChange;

	// Token: 0x040033D6 RID: 13270
	public UIButton btnGuildTagChange;

	// Token: 0x040033D7 RID: 13271
	public UIButton btnMOTDChange;

	// Token: 0x040033D8 RID: 13272
	public UIButton btnGoToGuildPowerStore;

	// Token: 0x040033D9 RID: 13273
	public UIButton btnMoreInfo;

	// Token: 0x040033DA RID: 13274
	public UIButton btnGoToGuildLeaderboards;

	// Token: 0x040033DB RID: 13275
	public UIInput guildName;

	// Token: 0x040033DC RID: 13276
	public UIInput guildTag;

	// Token: 0x040033DD RID: 13277
	public UILabel ServerStatus;

	// Token: 0x040033DE RID: 13278
	public UILabel guildHeaderName;

	// Token: 0x040033DF RID: 13279
	public UILabel guildShopHeaderName;

	// Token: 0x040033E0 RID: 13280
	public UILabel guildLeaderboardHeaderName;

	// Token: 0x040033E1 RID: 13281
	public UILabel guildInfo;

	// Token: 0x040033E2 RID: 13282
	public UILabel guildInfoName;

	// Token: 0x040033E3 RID: 13283
	public UILabel guildLevelLabel;

	// Token: 0x040033E4 RID: 13284
	public UILabel guildXpProgressLabel;

	// Token: 0x040033E5 RID: 13285
	public UISlider guildXpProgressSlider;

	// Token: 0x040033E6 RID: 13286
	public UILabel guildTaxRateLabel;

	// Token: 0x040033E7 RID: 13287
	public UILabel powerShopGuildGoldLabel;

	// Token: 0x040033E8 RID: 13288
	public UILabel infoScreenGoldLabel;

	// Token: 0x040033E9 RID: 13289
	public UIInput newGuildName;

	// Token: 0x040033EA RID: 13290
	public UIInput newGuildTag;

	// Token: 0x040033EB RID: 13291
	public UILabel updateGuildPageGuildName;

	// Token: 0x040033EC RID: 13292
	public UIInput motd;

	// Token: 0x040033ED RID: 13293
	public UISprite motdTextBox;

	// Token: 0x040033EE RID: 13294
	public static UIGuild instance;

	// Token: 0x040033EF RID: 13295
	public UIGuildMemberDetail detail;

	// Token: 0x040033F0 RID: 13296
	public GameObject BuyConfirmationWindow;

	// Token: 0x040033F1 RID: 13297
	public GameObject BuyConfirmationArmorIcon;

	// Token: 0x040033F2 RID: 13298
	public GameObject BuyConfirmationXpIcon;

	// Token: 0x040033F3 RID: 13299
	public GameObject BuyConfirmationGoldIcon;

	// Token: 0x040033F4 RID: 13300
	public GameObject BuyConfirmationAttackIcon;

	// Token: 0x040033F5 RID: 13301
	public static UIGuildShopItem.GuildPowerCategory ClickedItemPowerCategory;

	// Token: 0x040033F6 RID: 13302
	public UILabel buyConfirmationItemNameLabel;

	// Token: 0x040033F7 RID: 13303
	public UILabel buyConfirmationDescriptionLabel;

	// Token: 0x040033F8 RID: 13304
	public UILabel buyConfirmationCostLabel;

	// Token: 0x040033F9 RID: 13305
	public GameObject NotEnoughGoldWindow;

	// Token: 0x040033FA RID: 13306
	public GameObject EditTaxWindow;

	// Token: 0x040033FB RID: 13307
	public UIInput EditTaxInput;

	// Token: 0x040033FC RID: 13308
	public GameObject EditTaxButton;

	// Token: 0x040033FD RID: 13309
	public GameObject itemGOprefab;

	// Token: 0x040033FE RID: 13310
	private Transform container;

	// Token: 0x040033FF RID: 13311
	private List<UIInventoryGuildMember> itemGOs;

	// Token: 0x04003400 RID: 13312
	public GameObject shopItemCategoryPrefab;

	// Token: 0x04003401 RID: 13313
	public GameObject shopItemPrefab;

	// Token: 0x04003402 RID: 13314
	private Transform shopItemContainer;

	// Token: 0x04003403 RID: 13315
	private List<GameObject> shopItemGameObjects = new List<GameObject>();

	// Token: 0x04003404 RID: 13316
	private List<UIGuildShopItem> shopListItems = new List<UIGuildShopItem>();

	// Token: 0x04003405 RID: 13317
	public GameObject leaderboardItemPrefab;

	// Token: 0x04003406 RID: 13318
	public GameObject thisGuildLeaderboardItem;

	// Token: 0x04003407 RID: 13319
	private Transform leaderboardItemContainer;

	// Token: 0x04003408 RID: 13320
	private List<GameObject> leaderboardItemGameObjects = new List<GameObject>();

	// Token: 0x04003409 RID: 13321
	private List<UIGuildLeaderboardItem> leaderboardListItems = new List<UIGuildLeaderboardItem>();

	// Token: 0x0400340A RID: 13322
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x0400340B RID: 13323
	public UIGrid grid;

	// Token: 0x0400340C RID: 13324
	public UITable shopTable;

	// Token: 0x0400340D RID: 13325
	public UIGrid leaderboardGrid;

	// Token: 0x0400340E RID: 13326
	private UIInventoryGuildMember selected;

	// Token: 0x0400340F RID: 13327
	public GameObject CreateGuildContainer;

	// Token: 0x04003410 RID: 13328
	public GameObject GuildContainer;

	// Token: 0x04003411 RID: 13329
	public GameObject GuildInfoContainer;

	// Token: 0x04003412 RID: 13330
	public GameObject GuildUpdateInfoContainer;

	// Token: 0x04003413 RID: 13331
	public UILabel LeaveText;

	// Token: 0x04003414 RID: 13332
	public GameObject MainPage;

	// Token: 0x04003415 RID: 13333
	public GameObject PowerShopPage;

	// Token: 0x04003416 RID: 13334
	public GameObject LeaderboardPage;

	// Token: 0x04003417 RID: 13335
	public GameObject TaxLabelSprite;

	// Token: 0x04003418 RID: 13336
	public static int tsLastGuildReload;

	// Token: 0x04003419 RID: 13337
	public UILabel MotdCharacterCount;

	// Token: 0x0400341A RID: 13338
	private Item itemToBePurchased;

	// Token: 0x0400341B RID: 13339
	private DateTime tsLastLeaderboardRefresh = DateTime.MinValue;

	// Token: 0x0400341C RID: 13340
	private UIGuild.PageState pageState;

	// Token: 0x0400341D RID: 13341
	private bool taxRateChanged;

	// Token: 0x02000DFA RID: 3578
	private enum PageState
	{
		// Token: 0x04005320 RID: 21280
		main,
		// Token: 0x04005321 RID: 21281
		leaderboard,
		// Token: 0x04005322 RID: 21282
		shop
	}
}
