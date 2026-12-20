using System;

// Token: 0x0200057C RID: 1404
public class NotificationManager
{
	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x06002252 RID: 8786 RVA: 0x000CC9B8 File Offset: 0x000CABB8
	public static NotificationManager Instance
	{
		get
		{
			if (NotificationManager.instance == null)
			{
				NotificationManager.instance = new NotificationManager();
			}
			return NotificationManager.instance;
		}
	}

	// Token: 0x17000425 RID: 1061
	// (get) Token: 0x06002253 RID: 8787 RVA: 0x000CC9D0 File Offset: 0x000CABD0
	// (set) Token: 0x06002254 RID: 8788 RVA: 0x000CC9D8 File Offset: 0x000CABD8
	public bool AreNotificationsOn
	{
		get
		{
			return this.areNotificationsOn;
		}
		set
		{
			this.areNotificationsOn = value;
			if (!this.areNotificationsOn)
			{
				this.CancelAllNotifications();
			}
			if (NotificationManager.onNotificationSettingChange != null)
			{
				NotificationManager.onNotificationSettingChange(this.areNotificationsOn);
			}
		}
	}

	// Token: 0x06002255 RID: 8789 RVA: 0x000CCA06 File Offset: 0x000CAC06
	public static NotificationManager Init()
	{
		return NotificationManager.Instance;
	}

	// Token: 0x06002256 RID: 8790 RVA: 0x000CCA0D File Offset: 0x000CAC0D
	private NotificationManager()
	{
		bool isMobile = Platform.IsMobile;
	}

	// Token: 0x06002257 RID: 8791 RVA: 0x000CCA3A File Offset: 0x000CAC3A
	private void OnApplicationFocus(bool hasFocus)
	{
	}

	// Token: 0x06002258 RID: 8792 RVA: 0x000CCA3E File Offset: 0x000CAC3E
	private void ScheduleNotification(int delayInSeconds, string title, string text, int id)
	{
		if (!Platform.IsMobile || this.AreNotificationsOn)
		{
		}
	}

	// Token: 0x06002259 RID: 8793 RVA: 0x000CCA53 File Offset: 0x000CAC53
	private void CancelAndHideNotification(int id)
	{
		bool isMobile = Platform.IsMobile;
	}

	// Token: 0x0600225A RID: 8794 RVA: 0x000CCA5B File Offset: 0x000CAC5B
	private void CancelAllNotifications()
	{
	}

	// Token: 0x0600225B RID: 8795 RVA: 0x000CCA5D File Offset: 0x000CAC5D
	private static int GetNotificationID(NotificationManager.NotificationType type, int id)
	{
		return (type.ToString() + id.ToString()).GetHashCode();
	}

	// Token: 0x0600225C RID: 8796 RVA: 0x000CCA80 File Offset: 0x000CAC80
	public void ScheduleAdventureAwaitsNotification()
	{
		foreach (int num in this.reminders)
		{
			int notificationID = NotificationManager.GetNotificationID(NotificationManager.NotificationType.AdventureAwaits, num);
			NotificationManager.Instance.ScheduleNotification(num * 24 * 60 * 60, "More Adventures Await!", "Claim your Daily Reward and continue your Quest!", notificationID);
		}
	}

	// Token: 0x0600225D RID: 8797 RVA: 0x000CCAD0 File Offset: 0x000CACD0
	public void CancelAdventureAwaitsNotification()
	{
		foreach (int id in this.reminders)
		{
			int notificationID = NotificationManager.GetNotificationID(NotificationManager.NotificationType.AdventureAwaits, id);
			this.CancelAndHideNotification(notificationID);
		}
	}

	// Token: 0x0600225E RID: 8798 RVA: 0x000CCB08 File Offset: 0x000CAD08
	public void ScheduleCraftReadyNotification(Merge merge)
	{
		int notificationID = NotificationManager.GetNotificationID(NotificationManager.NotificationType.CraftReady, merge.MergeID);
		this.ScheduleNotification((int)(merge.MergeMinutes * 60f), "Crafting complete!", "Claim your item!", notificationID);
	}

	// Token: 0x0600225F RID: 8799 RVA: 0x000CCB40 File Offset: 0x000CAD40
	public void HideCraftReadyNotification(Merge merge)
	{
		int notificationID = NotificationManager.GetNotificationID(NotificationManager.NotificationType.CraftReady, merge.MergeID);
		this.CancelAndHideNotification(notificationID);
	}

	// Token: 0x06002260 RID: 8800 RVA: 0x000CCB64 File Offset: 0x000CAD64
	public void ScheduleDailyRewardReadyNotification()
	{
		int num = (int)(Session.MyPlayerData.RewardDate - GameTime.ServerTime).TotalSeconds;
		if (num <= 0)
		{
			num = 86400;
		}
		int notificationID = NotificationManager.GetNotificationID(NotificationManager.NotificationType.DailyRewardReady, 0);
		this.ScheduleNotification(num, "Daily reward available!", "Claim your Daily Reward!", notificationID);
	}

	// Token: 0x06002261 RID: 8801 RVA: 0x000CCBB4 File Offset: 0x000CADB4
	public void HideDailyRewardReadyNotification()
	{
		int notificationID = NotificationManager.GetNotificationID(NotificationManager.NotificationType.DailyRewardReady, 0);
		this.CancelAndHideNotification(notificationID);
	}

	// Token: 0x04001FA4 RID: 8100
	private static NotificationManager instance;

	// Token: 0x04001FA5 RID: 8101
	public static NotificationManager.NotificationSettingEventHandler onNotificationSettingChange;

	// Token: 0x04001FA6 RID: 8102
	private bool areNotificationsOn = true;

	// Token: 0x04001FA7 RID: 8103
	private readonly int[] reminders = new int[]
	{
		3,
		7,
		30,
		60,
		90,
		120,
		150,
		180,
		210,
		240,
		270,
		300,
		330,
		360
	};

	// Token: 0x02000B81 RID: 2945
	private enum NotificationType
	{
		// Token: 0x04004798 RID: 18328
		CraftReady,
		// Token: 0x04004799 RID: 18329
		DailyRewardReady,
		// Token: 0x0400479A RID: 18330
		AdventureAwaits
	}

	// Token: 0x02000B82 RID: 2946
	// (Invoke) Token: 0x060045CC RID: 17868
	public delegate void NotificationSettingEventHandler(bool notificationsEnabled);
}
