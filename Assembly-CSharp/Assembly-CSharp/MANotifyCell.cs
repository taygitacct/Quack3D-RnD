using System;
using UnityEngine;

// Token: 0x02000139 RID: 313
[AddComponentMenu("Interactivity/Machine Actions/MA Notify Cell")]
public class MANotifyCell : ListenerAction
{
	// Token: 0x040003F5 RID: 1013
	public string Message;

	// Token: 0x040003F6 RID: 1014
	public GameNotificationType NotificationType = GameNotificationType.Both;

	// Token: 0x040003F7 RID: 1015
	public bool PlayerOnly;
}
