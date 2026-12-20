using System;
using System.Linq;

// Token: 0x020006BA RID: 1722
public class UINotificationMail : UINotificationIcon
{
	// Token: 0x0600319D RID: 12701 RVA: 0x0015D108 File Offset: 0x0015B308
	public override bool ShouldIBeOn()
	{
		bool flag = Session.MyPlayerData.mailbox.Any((MailMessage p) => !p.hasSeen);
		if (this.notifIcon != null)
		{
			this.notifIcon.SetActive(flag);
		}
		return flag;
	}
}
