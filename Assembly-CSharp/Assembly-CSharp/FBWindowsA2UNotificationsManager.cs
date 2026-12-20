using System;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000045 RID: 69
public class FBWindowsA2UNotificationsManager : MonoBehaviour
{
	// Token: 0x060001D9 RID: 473 RVA: 0x0000D5B8 File Offset: 0x0000B7B8
	public void ScheduleButton()
	{
		this.Logger.DebugLog("Scheduling notification ...");
		FB.ScheduleAppToUserNotification(this.TitleText.text, this.BodyText.text, new Uri(this.MediaText.text), int.Parse(this.TimeIntervalText.text), this.PayloadText.text, new FacebookDelegate<IScheduleAppToUserNotificationResult>(this.A2UNotificationCallback));
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0000D627 File Offset: 0x0000B827
	private void A2UNotificationCallback(IScheduleAppToUserNotificationResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Notification scheduled correctly.");
	}

	// Token: 0x04000175 RID: 373
	public FBWindowsLogsManager Logger;

	// Token: 0x04000176 RID: 374
	public InputField TitleText;

	// Token: 0x04000177 RID: 375
	public InputField BodyText;

	// Token: 0x04000178 RID: 376
	public InputField MediaText;

	// Token: 0x04000179 RID: 377
	public InputField PayloadText;

	// Token: 0x0400017A RID: 378
	public InputField TimeIntervalText;
}
