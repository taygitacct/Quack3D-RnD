using System;

// Token: 0x02000662 RID: 1634
public class UIDailyTaskNotification : UINotificationIcon
{
	// Token: 0x06002AA1 RID: 10913 RVA: 0x000FA23C File Offset: 0x000F843C
	public override bool ShouldIBeOn()
	{
		bool flag = false;
		for (int i = 0; i < Session.MyPlayerData.serverDailyTasks.Count; i++)
		{
			if (Session.MyPlayerData.charDailyTasks[i].curQty >= Session.MyPlayerData.serverDailyTasks[i].targetQty && !Session.MyPlayerData.charDailyTasks[i].collected)
			{
				flag = true;
			}
		}
		if (this.notifIcon != null)
		{
			this.notifIcon.SetActive(flag);
		}
		return flag;
	}
}
