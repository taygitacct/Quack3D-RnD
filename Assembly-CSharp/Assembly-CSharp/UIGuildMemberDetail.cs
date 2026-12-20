using System;
using UnityEngine;

// Token: 0x02000750 RID: 1872
public class UIGuildMemberDetail : MonoBehaviour
{
	// Token: 0x140000EA RID: 234
	// (add) Token: 0x0600362B RID: 13867 RVA: 0x0017C8DC File Offset: 0x0017AADC
	// (remove) Token: 0x0600362C RID: 13868 RVA: 0x0017C914 File Offset: 0x0017AB14
	public event Action Refresh;

	// Token: 0x0600362D RID: 13869 RVA: 0x0017C949 File Offset: 0x0017AB49
	public void Init(GuildMember guildMember)
	{
		this.member = guildMember;
		this.LabelName.text = guildMember.Name;
		this.RefreshView();
	}

	// Token: 0x0600362E RID: 13870 RVA: 0x0017C969 File Offset: 0x0017AB69
	public void RoleUpdated(bool leaveGuild)
	{
		if (leaveGuild)
		{
			return;
		}
		this.RefreshView();
	}

	// Token: 0x0600362F RID: 13871 RVA: 0x0017C978 File Offset: 0x0017AB78
	private void RefreshView()
	{
		string text = this.member.OnSameServer ? "[FFFFFF]" : "[BBBBBB]";
		this.LabelStatus.text = (this.member.IsOnline ? ("Server - " + text + this.member.ServerName + "[-]") : (text + this.member.ServerName + "[-]"));
		if (this.member.ServerID > 0)
		{
			this.BtnWhisper.isEnabled = this.member.OnSameServer;
			this.BtnInvite.isEnabled = this.member.OnSameServer;
			this.BtnSummon.isEnabled = this.member.OnSameServer;
			this.BtnGoto.isEnabled = true;
		}
		else
		{
			this.BtnGoto.isEnabled = false;
			this.BtnSummon.isEnabled = false;
			this.BtnWhisper.isEnabled = false;
			this.BtnInvite.isEnabled = false;
			this.BtnKick.isEnabled = false;
			this.BtnPromote.isEnabled = false;
			this.BtnDemote.isEnabled = false;
		}
		this.BtnKick.isEnabled = Session.MyPlayerData.Guild.HasAuthority(this.member.ID, false);
		this.BtnPromote.isEnabled = Session.MyPlayerData.Guild.HasAuthority(this.member.ID, true);
		this.BtnDemote.isEnabled = (Session.MyPlayerData.Guild.HasAuthority(this.member.ID, true) && this.member.GuildRole > GuildRole.Member);
	}

	// Token: 0x06003630 RID: 13872 RVA: 0x0017CB24 File Offset: 0x0017AD24
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnGoto.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.GotoClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnSummon.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.SummonClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.CloseClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnWhisper.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.WhisperClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.BtnInvite.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.InviteClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.BtnKick.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.KickMember));
		UIEventListener uieventListener7 = UIEventListener.Get(this.BtnPromote.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.PromoteMember));
		UIEventListener uieventListener8 = UIEventListener.Get(this.BtnDemote.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.DemoteMember));
		Session.MyPlayerData.GuildsUpdated += this.RoleUpdated;
		this.Tint.SetActive(true);
	}

	// Token: 0x06003631 RID: 13873 RVA: 0x0017CCDC File Offset: 0x0017AEDC
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnGoto.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.GotoClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnSummon.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.SummonClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.CloseClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnKick.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.KickMember));
		UIEventListener uieventListener5 = UIEventListener.Get(this.BtnWhisper.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.WhisperClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.BtnInvite.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.InviteClick));
		UIEventListener uieventListener7 = UIEventListener.Get(this.BtnPromote.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.PromoteMember));
		UIEventListener uieventListener8 = UIEventListener.Get(this.BtnDemote.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.DemoteMember));
		Session.MyPlayerData.GuildsUpdated -= this.RoleUpdated;
	}

	// Token: 0x06003632 RID: 13874 RVA: 0x0017CE88 File Offset: 0x0017B088
	private void GotoClick(GameObject go)
	{
		this.Tint.SetActive(true);
		if (this.member.OnSameServer)
		{
			Game.Instance.SendGotoRequest(this.member.ID, "");
			return;
		}
		if (this.member.IsOnline)
		{
			Confirmation.Show("Switch Server", "This player is on a different server. Would you like to switch servers?", delegate(bool b)
			{
				if (b)
				{
					Session.pendingGoto = new GotoInfo(this.member.SummonLink);
					AEC.getInstance().sendRequest(new RequestDisconnect());
				}
			}, false, true, false);
			return;
		}
		Chat.Notify(this.member.Name + " is not online right now. Please try again later.", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x06003633 RID: 13875 RVA: 0x0017CF18 File Offset: 0x0017B118
	private void SummonClick(GameObject go)
	{
		this.Tint.SetActive(true);
		if (!this.member.IsOnline)
		{
			Chat.Notify(this.member.Name + " is not online right now. Please try again later.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (!this.member.OnSameServer)
		{
			Chat.Notify(this.member.Name + " is not on this server. Please try again later.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Confirmation.Show("Summon Member", "Would you like to invite " + this.member.Name + " to join you?", delegate(bool b)
		{
			if (b)
			{
				RequestSummon requestSummon = new RequestSummon();
				requestSummon.CharID = Session.MyPlayerData.ID;
				requestSummon.TargetCharID = this.member.ID;
				Game.Instance.aec.sendRequest(requestSummon);
				Chat.Notify("Invited " + this.member.Name, "[FFB71C]", Chat.FilterType.Notification);
			}
		}, false, true, false);
	}

	// Token: 0x06003634 RID: 13876 RVA: 0x0017CFC0 File Offset: 0x0017B1C0
	private void WhisperClick(GameObject go)
	{
		this.Tint.SetActive(false);
		Chat.Instance.SetWhisper(this.member.Name);
		Chat.Instance.Focus();
	}

	// Token: 0x06003635 RID: 13877 RVA: 0x0017CFF0 File Offset: 0x0017B1F0
	private void InviteClick(GameObject _)
	{
		if (PartyManager.IsPartyFull())
		{
			Notification.ShowText("Party is full", 3f);
			return;
		}
		if (PartyManager.IsMember(this.member.ID))
		{
			Chat.Notify("You are already in a party with " + this.member.Name, "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Game.Instance.SendPartyInviteRequest(this.member.Name);
	}

	// Token: 0x06003636 RID: 13878 RVA: 0x0017D05C File Offset: 0x0017B25C
	private void CloseClick(GameObject go)
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003637 RID: 13879 RVA: 0x0017D06C File Offset: 0x0017B26C
	private void KickMember(GameObject go)
	{
		this.Tint.SetActive(true);
		Confirmation.Show("Kick Guild Member", "Are you sure you want to kick " + this.member.Name + " from the Guild?", delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendKickGuildMemberRequest(this.member.ID);
				Action refresh = this.Refresh;
				if (refresh != null)
				{
					refresh();
				}
				base.gameObject.SetActive(false);
			}
		}, false, true, false);
	}

	// Token: 0x06003638 RID: 13880 RVA: 0x0017D0B8 File Offset: 0x0017B2B8
	private void PromoteMember(GameObject go)
	{
		this.Tint.SetActive(true);
		if (Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader && this.member.GuildRole == GuildRole.Officer)
		{
			this.Tint.SetActive(true);
			Confirmation.Show("Promote Guild Member", string.Format("Promote {0} to {1}? ", this.member.Name, this.member.GuildRole + 1) + "NOTE: This will replace you as Leader! You cannot undo this. Are you sure?", delegate(bool b)
			{
				if (b)
				{
					Game.Instance.SendGuildChangeRoleRequest(Session.MyPlayerData.ID, this.member.ID, Session.MyPlayerData.Guild.guildID, (byte)(this.member.GuildRole + 1), true);
					Action refresh = this.Refresh;
					if (refresh == null)
					{
						return;
					}
					refresh();
				}
			}, false, true, false);
			return;
		}
		Confirmation.Show("Promote Guild Member", string.Format("Promote {0} to {1}?", this.member.Name, this.member.GuildRole + 1), delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendGuildChangeRoleRequest(Session.MyPlayerData.ID, this.member.ID, Session.MyPlayerData.Guild.guildID, (byte)(this.member.GuildRole + 1), false);
				Action refresh = this.Refresh;
				if (refresh == null)
				{
					return;
				}
				refresh();
			}
		}, false, true, false);
	}

	// Token: 0x06003639 RID: 13881 RVA: 0x0017D188 File Offset: 0x0017B388
	private void DemoteMember(GameObject go)
	{
		this.Tint.SetActive(true);
		Confirmation.Show("Demote Guild Member", string.Format("Demote {0} to {1}?", this.member.Name, this.member.GuildRole + -1), delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendGuildChangeRoleRequest(Session.MyPlayerData.ID, this.member.ID, Session.MyPlayerData.Guild.guildID, (byte)(this.member.GuildRole - GuildRole.Officer), false);
				Action refresh = this.Refresh;
				if (refresh == null)
				{
					return;
				}
				refresh();
			}
		}, false, true, false);
	}

	// Token: 0x0400341E RID: 13342
	public UILabel LabelName;

	// Token: 0x0400341F RID: 13343
	public UILabel LabelStatus;

	// Token: 0x04003420 RID: 13344
	public UIButton BtnGoto;

	// Token: 0x04003421 RID: 13345
	public UIButton BtnSummon;

	// Token: 0x04003422 RID: 13346
	public UIButton BtnKick;

	// Token: 0x04003423 RID: 13347
	public UIButton BtnClose;

	// Token: 0x04003424 RID: 13348
	public UIButton BtnWhisper;

	// Token: 0x04003425 RID: 13349
	public UIButton BtnPromote;

	// Token: 0x04003426 RID: 13350
	public UIButton BtnDemote;

	// Token: 0x04003427 RID: 13351
	public UIButton BtnInvite;

	// Token: 0x04003428 RID: 13352
	public GameObject Tint;

	// Token: 0x04003429 RID: 13353
	public GuildMember member;
}
