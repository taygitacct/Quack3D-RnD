using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200069B RID: 1691
public class UIMailDetail : MonoBehaviour
{
	// Token: 0x06002EE2 RID: 12002 RVA: 0x0012DB54 File Offset: 0x0012BD54
	public void Load(MailMessage mail)
	{
		this.mail = mail;
		this.lblDate.text = mail.receivedDate.ToString("yyyy-MM-dd");
		this.lblSubject.text = mail.subject;
		this.lblSender.text = mail.sender;
		this.lblMessage.text = mail.message;
		this.lblGoldReward.text = mail.goldReward.ToString();
		this.lblDCReward.text = mail.dcReward.ToString();
		if (mail.subject == null)
		{
			mail.subject = "";
		}
		if (mail.sender == null)
		{
			mail.sender = "";
		}
		if (mail.message == null)
		{
			mail.message = "";
		}
		if (SettingsManager.IsChatFiltered)
		{
			ChatFilteredMessage chatFilteredMessage = this.chatFilter.ProfanityCheck(mail.subject, false);
			if (chatFilteredMessage.code > 0)
			{
				this.lblSubject.text = chatFilteredMessage.maskedMessage;
			}
			ChatFilteredMessage chatFilteredMessage2 = this.chatFilter.ProfanityCheck(mail.sender, false);
			if (chatFilteredMessage.code > 0)
			{
				this.lblSender.text = chatFilteredMessage2.maskedMessage;
			}
			if (chatFilteredMessage2.maskedMessage == null)
			{
				this.lblSender.text = mail.sender;
			}
			ChatFilteredMessage chatFilteredMessage3 = this.chatFilter.ProfanityCheck(mail.message, false);
			if (chatFilteredMessage.code > 0)
			{
				this.lblMessage.text = chatFilteredMessage3.maskedMessage;
			}
		}
		this.DevMail.gameObject.SetActive(false);
		this.NormalMail.gameObject.SetActive(true);
		this.itemTemplate.gameObject.SetActive(false);
		this.itemGOpool = new ObjectPool<GameObject>(this.itemTemplate.gameObject, 0);
		this.container = this.itemTemplate.transform;
		this.btnReport.SetActive(mail.Type != MailMessage.MailType.Global);
		this.UpdateIcon();
	}

	// Token: 0x06002EE3 RID: 12003 RVA: 0x0012DD44 File Offset: 0x0012BF44
	private void UpdateIcon()
	{
		if (!string.IsNullOrEmpty(this.mail.icon))
		{
			this.Icon.spriteName = this.mail.icon;
			return;
		}
		if (this.mail.Type == MailMessage.MailType.Global)
		{
			this.Icon.spriteName = "aq3d_icon_mail_letter_AE_Dev_64";
			return;
		}
		if (this.mail.hasSeen)
		{
			this.Icon.spriteName = "aq3d_icon_mail_letter_Open_blue_64";
			return;
		}
		this.Icon.spriteName = "aq3d_icon_mail_letter_New_green_64";
	}

	// Token: 0x06002EE4 RID: 12004 RVA: 0x0012DDC8 File Offset: 0x0012BFC8
	public void LoadRewardUI()
	{
		foreach (UIItem uiitem in this.itemGOs)
		{
			this.itemGOpool.Release(uiitem.gameObject);
		}
		this.itemGOs.Clear();
		if (this.mail.rewardItems.Count <= 0)
		{
			this.DevMail.gameObject.SetActive(false);
			this.NormalMail.gameObject.SetActive(true);
			return;
		}
		this.DevMail.gameObject.SetActive(true);
		this.NormalMail.gameObject.SetActive(false);
		if (this.mail.hasRedeemed)
		{
			this.itemClaimUI.SetActive(false);
		}
		else
		{
			this.itemClaimUI.SetActive(true);
			foreach (RewardItem rewardItem in this.mail.rewardItems)
			{
				GameObject gameObject = this.itemGOpool.Get();
				gameObject.transform.SetParent(this.container.parent, false);
				gameObject.SetActive(true);
				UIItem component = gameObject.GetComponent<UIItem>();
				component.Init(Items.Get(rewardItem.ItemID));
				this.itemGOs.Add(component);
			}
		}
		int num = (int)(this.mail.receivedDate.AddDays(90.0) - GameTime.ServerTime).TotalDays;
		if (num > 0)
		{
			this.expiryText.text = "Expires in " + num.ToString() + " Days.";
			return;
		}
		this.expiryText.text = "Expires Today.";
	}

	// Token: 0x06002EE5 RID: 12005 RVA: 0x0012DFAC File Offset: 0x0012C1AC
	public void OnMailItemClaimClicked()
	{
		Game.Instance.SendMailItemClaimRequest(this.mail.id);
		this.mail.hasRedeemed = true;
		this.itemClaimUI.SetActive(false);
	}

	// Token: 0x06002EE6 RID: 12006 RVA: 0x0012DFDC File Offset: 0x0012C1DC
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
				this.mainMenu.RefreshMailList();
				this.mainMenu.Back();
			}
		}, false, true, false);
	}

	// Token: 0x06002EE7 RID: 12007 RVA: 0x0012E02A File Offset: 0x0012C22A
	public void onReportClicked()
	{
		UICharReport.Show(this.mail.sender, null, 4, this.mail.id);
	}

	// Token: 0x06002EE8 RID: 12008 RVA: 0x0012E049 File Offset: 0x0012C249
	public void OnReplyClick()
	{
		this.mainMenu.composeDetail.Show(this.mail.sender);
	}

	// Token: 0x04002CE5 RID: 11493
	public UILabel lblDate;

	// Token: 0x04002CE6 RID: 11494
	public UILabel lblSubject;

	// Token: 0x04002CE7 RID: 11495
	public UILabel lblSender;

	// Token: 0x04002CE8 RID: 11496
	public UILabel lblMessage;

	// Token: 0x04002CE9 RID: 11497
	public UILabel lblGoldReward;

	// Token: 0x04002CEA RID: 11498
	public UILabel lblDCReward;

	// Token: 0x04002CEB RID: 11499
	public UISprite Icon;

	// Token: 0x04002CEC RID: 11500
	public UIMail mainMenu;

	// Token: 0x04002CED RID: 11501
	public GameObject DetailObject;

	// Token: 0x04002CEE RID: 11502
	public MailMessage mail;

	// Token: 0x04002CEF RID: 11503
	public UIButton itemClaim;

	// Token: 0x04002CF0 RID: 11504
	public GameObject itemClaimUI;

	// Token: 0x04002CF1 RID: 11505
	public GameObject NormalMail;

	// Token: 0x04002CF2 RID: 11506
	public GameObject DevMail;

	// Token: 0x04002CF3 RID: 11507
	public UIItem itemTemplate;

	// Token: 0x04002CF4 RID: 11508
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04002CF5 RID: 11509
	private Transform container;

	// Token: 0x04002CF6 RID: 11510
	private List<UIItem> itemGOs = new List<UIItem>();

	// Token: 0x04002CF7 RID: 11511
	public UILabel expiryText;

	// Token: 0x04002CF8 RID: 11512
	private ChatFilter chatFilter = new ChatFilter();

	// Token: 0x04002CF9 RID: 11513
	public GameObject btnReport;
}
