using System;
using UnityEngine;

// Token: 0x020000AD RID: 173
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Notify Player")]
public class CTANotifyPlayer : ClientTriggerAction
{
	// Token: 0x0600033A RID: 826 RVA: 0x00012368 File Offset: 0x00010568
	protected override void OnExecute()
	{
		if ((this.NotificationType & GameNotificationType.Chat) == GameNotificationType.Chat)
		{
			Chat.Notify(this.Text, "[FFB71C]", Chat.FilterType.Notification);
		}
		if ((this.NotificationType & GameNotificationType.Standard) == GameNotificationType.Standard)
		{
			Notification.ShowText(this.Text, 3f);
		}
	}

	// Token: 0x04000293 RID: 659
	public string Text;

	// Token: 0x04000294 RID: 660
	public GameNotificationType NotificationType = GameNotificationType.Both;
}
