using System;
using UnityEngine;

// Token: 0x0200069C RID: 1692
public class UIMailItem : MonoBehaviour
{
	// Token: 0x140000DE RID: 222
	// (add) Token: 0x06002EEC RID: 12012 RVA: 0x0012E0F0 File Offset: 0x0012C2F0
	// (remove) Token: 0x06002EED RID: 12013 RVA: 0x0012E128 File Offset: 0x0012C328
	public event Action<UIMailItem> Clicked;

	// Token: 0x06002EEE RID: 12014 RVA: 0x0012E160 File Offset: 0x0012C360
	public void Init(MailMessage mail)
	{
		this.mail = mail;
		this.Title.text = mail.subject;
		this.Sender.text = mail.sender;
		if (mail.subject == null)
		{
			mail.subject = "";
		}
		if (mail.sender == null)
		{
			mail.sender = "";
		}
		if (SettingsManager.IsChatFiltered)
		{
			ChatFilteredMessage chatFilteredMessage = this.chatFilter.ProfanityCheck(mail.subject, false);
			if (chatFilteredMessage.code > 0)
			{
				this.Title.text = chatFilteredMessage.maskedMessage;
			}
			ChatFilteredMessage chatFilteredMessage2 = this.chatFilter.ProfanityCheck(mail.sender, false);
			if (chatFilteredMessage.code > 0)
			{
				this.Sender.text = chatFilteredMessage2.maskedMessage;
				if (chatFilteredMessage2.maskedMessage == null)
				{
					this.Sender.text = mail.sender;
				}
			}
		}
		if (mail.favorited)
		{
			this.favBtn.gameObject.GetComponent<UISprite>().color = Color.yellow;
		}
		else
		{
			this.favBtn.gameObject.GetComponent<UISprite>().color = Color.gray;
		}
		this.UpdateIcon();
	}

	// Token: 0x06002EEF RID: 12015 RVA: 0x0012E280 File Offset: 0x0012C480
	private void UpdateIcon()
	{
		if (!string.IsNullOrEmpty(this.mail.icon))
		{
			this.mailIcon.spriteName = this.mail.icon;
			return;
		}
		if (this.mail.Type == MailMessage.MailType.Global)
		{
			this.mailIcon.spriteName = "aq3d_icon_mail_letter_AE_Dev_64";
			return;
		}
		if (this.mail.hasSeen)
		{
			this.mailIcon.spriteName = "aq3d_icon_mail_letter_Open_blue_64";
			return;
		}
		this.mailIcon.spriteName = "aq3d_icon_mail_letter_New_green_64";
	}

	// Token: 0x06002EF0 RID: 12016 RVA: 0x0012E303 File Offset: 0x0012C503
	private void OnClick()
	{
		this.OnClicked();
	}

	// Token: 0x06002EF1 RID: 12017 RVA: 0x0012E30C File Offset: 0x0012C50C
	protected void OnClicked()
	{
		Action<UIMailItem> clicked = this.Clicked;
		if (clicked != null)
		{
			clicked(this);
		}
		if (!this.mail.hasSeen)
		{
			Game.Instance.SendSeenMailRequest(this.mail.id);
			this.mail.hasSeen = true;
			this.UpdateIcon();
		}
	}

	// Token: 0x06002EF2 RID: 12018 RVA: 0x0012E360 File Offset: 0x0012C560
	public void OnDeleteMailClicked()
	{
		if (this.mail.favorited)
		{
			MessageBox.Show("Cannot Delete", "You cannot delete mail that is favorited.", "Gotcha", null);
			return;
		}
		Confirmation.Show("Delete", "Deleting mail is permanent. Are you sure you want to delete this mail?", delegate(bool b)
		{
			if (b)
			{
				Game.Instance.SendDeleteMailRequest(this.mail.id);
				Session.MyPlayerData.mailbox.RemoveAll((MailMessage p) => p.id == this.mail.id);
				this.uimail.RefreshMailList();
			}
		}, false, true, false);
	}

	// Token: 0x06002EF3 RID: 12019 RVA: 0x0012E3B0 File Offset: 0x0012C5B0
	public void OnFavoriteClick()
	{
		if (!this.mail.favorited)
		{
			this.mail.favorited = true;
			this.favBtn.gameObject.GetComponent<UISprite>().color = Color.yellow;
			return;
		}
		this.mail.favorited = false;
		this.favBtn.gameObject.GetComponent<UISprite>().color = Color.gray;
	}

	// Token: 0x04002CFA RID: 11514
	public UILabel Title;

	// Token: 0x04002CFB RID: 11515
	public UILabel Sender;

	// Token: 0x04002CFD RID: 11517
	public MailMessage mail;

	// Token: 0x04002CFE RID: 11518
	public UIButton trashBtn;

	// Token: 0x04002CFF RID: 11519
	public UIMail uimail;

	// Token: 0x04002D00 RID: 11520
	public GameObject favBtn;

	// Token: 0x04002D01 RID: 11521
	public UISprite mailIcon;

	// Token: 0x04002D02 RID: 11522
	private ChatFilter chatFilter = new ChatFilter();
}
