using System;

// Token: 0x0200066D RID: 1645
public class UIFriendsListNotification : UINotificationIcon
{
	// Token: 0x06002C44 RID: 11332 RVA: 0x00119490 File Offset: 0x00117690
	public override bool ShouldIBeOn()
	{
		bool flag = Session.MyPlayerData.friendRequests.Count > 0;
		if (this.notifIcon != null)
		{
			this.notifIcon.SetActive(flag);
		}
		return flag;
	}
}
