using System;
using UnityEngine;

// Token: 0x0200074C RID: 1868
public class UIFriendDetail : MonoBehaviour
{
	// Token: 0x060035D8 RID: 13784 RVA: 0x00179C60 File Offset: 0x00177E60
	public void Init(FriendData f)
	{
		this.friend = f;
		this.LabelName.text = f.strName;
		string text = f.OnSameServer ? "[FFFFFF]" : "[BBBBBB]";
		this.LabelStatus.text = (f.IsOnline ? ("Server - " + text + f.ServerName + "[-]") : (text + f.ServerName + "[-]"));
		if (f.ServerID > 0)
		{
			this.BtnWhisper.isEnabled = this.friend.OnSameServer;
			this.btnParty.isEnabled = this.friend.OnSameServer;
			this.BtnSummon.isEnabled = this.friend.OnSameServer;
			this.BtnGoto.isEnabled = true;
			return;
		}
		this.BtnGoto.isEnabled = false;
		this.BtnSummon.isEnabled = false;
		this.BtnWhisper.isEnabled = false;
		this.btnParty.isEnabled = false;
	}

	// Token: 0x060035D9 RID: 13785 RVA: 0x00179D60 File Offset: 0x00177F60
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnGoto.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.GotoClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnSummon.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.SummonClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnRemove.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.RemoveClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.CloseClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.BtnWhisper.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.WhisperClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnParty.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnPartyClick));
		this.Tint.SetActive(true);
	}

	// Token: 0x060035DA RID: 13786 RVA: 0x00179EA0 File Offset: 0x001780A0
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnGoto.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.GotoClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnSummon.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.SummonClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnRemove.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.RemoveClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.CloseClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.BtnWhisper.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.WhisperClick));
	}

	// Token: 0x060035DB RID: 13787 RVA: 0x00179FA4 File Offset: 0x001781A4
	private void GotoClick(GameObject go)
	{
		this.Tint.SetActive(true);
		if (this.friend.OnSameServer)
		{
			Game.Instance.SendGotoRequest(this.friend.FriendID, "");
			return;
		}
		if (this.friend.IsOnline)
		{
			Confirmation.Show("Switch Server", "Your friend is on a different server.  Would you like to switch servers?", delegate(bool b)
			{
				if (b)
				{
					Session.pendingGoto = new GotoInfo(this.friend.SummonLink);
					AEC.getInstance().sendRequest(new RequestDisconnect());
				}
			}, false, true, false);
			return;
		}
		Chat.Notify(this.friend.strName + " is not online right now.  Please try again later.", "[FFB71C]", Chat.FilterType.Notification);
	}

	// Token: 0x060035DC RID: 13788 RVA: 0x0017A034 File Offset: 0x00178234
	private void SummonClick(GameObject go)
	{
		this.Tint.SetActive(true);
		if (!this.friend.IsOnline)
		{
			Chat.Notify(this.friend.strName + " is not online right now.  Please try again later.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		if (!this.friend.OnSameServer)
		{
			Chat.Notify(this.friend.strName + " is not on this server.  Please try again later.", "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Confirmation.Show("Summon Friend", "Would you like to invite " + this.friend.strName + " to join you?", delegate(bool b)
		{
			if (b)
			{
				RequestSummon requestSummon = new RequestSummon();
				requestSummon.CharID = Session.MyPlayerData.ID;
				requestSummon.TargetCharID = this.friend.FriendID;
				Game.Instance.aec.sendRequest(requestSummon);
				Chat.Notify("Invited " + this.friend.strName, "[FFB71C]", Chat.FilterType.Notification);
			}
		}, false, true, false);
	}

	// Token: 0x060035DD RID: 13789 RVA: 0x0017A0DC File Offset: 0x001782DC
	private void WhisperClick(GameObject go)
	{
		this.Tint.SetActive(false);
		Chat.Instance.SetWhisper(this.friend.strName);
		Chat.Instance.Focus();
	}

	// Token: 0x060035DE RID: 13790 RVA: 0x0017A109 File Offset: 0x00178309
	private void CloseClick(GameObject go)
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060035DF RID: 13791 RVA: 0x0017A118 File Offset: 0x00178318
	public void OnPartyClick(GameObject g)
	{
		if (PartyManager.IsPartyFull())
		{
			Notification.ShowText("Party is full", 3f);
			return;
		}
		if (PartyManager.IsMember(this.friend.FriendID))
		{
			Chat.Notify("You are already in a party with " + this.friend.strName, "[FFB71C]", Chat.FilterType.Notification);
			return;
		}
		Game.Instance.SendPartyInviteRequest(this.friend.strName);
	}

	// Token: 0x060035E0 RID: 13792 RVA: 0x0017A184 File Offset: 0x00178384
	private void RemoveClick(GameObject go)
	{
		this.Tint.SetActive(true);
		Confirmation.Show("Remove Friend", "Are you sure you  don't want to be friends with " + this.friend.strName + "?", delegate(bool b)
		{
			if (b)
			{
				RequestFriendDelete requestFriendDelete = new RequestFriendDelete();
				requestFriendDelete.CharID = Session.MyPlayerData.ID;
				requestFriendDelete.FriendID = this.friend.FriendID;
				Game.Instance.aec.sendRequest(requestFriendDelete);
			}
		}, false, true, false);
	}

	// Token: 0x040033B3 RID: 13235
	public UILabel LabelName;

	// Token: 0x040033B4 RID: 13236
	public UILabel LabelStatus;

	// Token: 0x040033B5 RID: 13237
	public UIButton BtnGoto;

	// Token: 0x040033B6 RID: 13238
	public UIButton BtnSummon;

	// Token: 0x040033B7 RID: 13239
	public UIButton BtnRemove;

	// Token: 0x040033B8 RID: 13240
	public UIButton BtnClose;

	// Token: 0x040033B9 RID: 13241
	public UIButton BtnWhisper;

	// Token: 0x040033BA RID: 13242
	public UIButton btnParty;

	// Token: 0x040033BB RID: 13243
	public UILabel BtnWhisperText;

	// Token: 0x040033BC RID: 13244
	public GameObject Buttons;

	// Token: 0x040033BD RID: 13245
	public GameObject Tint;

	// Token: 0x040033BE RID: 13246
	public FriendData friend;
}
