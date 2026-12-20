using System;
using System.Collections.Generic;

// Token: 0x0200069D RID: 1693
public class UIMailNotification : UINotificationIcon
{
	// Token: 0x06002EF7 RID: 12023 RVA: 0x0012E490 File Offset: 0x0012C690
	public override bool ShouldIBeOn()
	{
		bool flag = false;
		using (List<MailMessage>.Enumerator enumerator = Session.MyPlayerData.mailbox.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.hasSeen)
				{
					flag = true;
				}
			}
		}
		if (this.notifIcon != null)
		{
			this.notifIcon.SetActive(flag);
		}
		return flag;
	}
}
