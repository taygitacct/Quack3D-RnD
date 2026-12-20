using System;
using UnityEngine;

// Token: 0x0200013A RID: 314
[AddComponentMenu("Interactivity/Machine Actions/MA Notify Team Cell")]
public class MANotifyTeamCell : ListenerAction
{
	// Token: 0x040003F8 RID: 1016
	public string Message;

	// Token: 0x040003F9 RID: 1017
	public GameNotificationType NotificationType = GameNotificationType.Both;

	// Token: 0x040003FA RID: 1018
	public int teamID;
}
