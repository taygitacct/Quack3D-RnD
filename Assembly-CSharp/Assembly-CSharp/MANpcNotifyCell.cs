using System;
using UnityEngine;

// Token: 0x0200013D RID: 317
[AddComponentMenu("Interactivity/Machine Actions/MA Npc Notify Cell")]
public class MANpcNotifyCell : ListenerAction
{
	// Token: 0x04000405 RID: 1029
	public NPCSpawn npc;

	// Token: 0x04000406 RID: 1030
	public int NPCSpawnID;

	// Token: 0x04000407 RID: 1031
	public int cellID;

	// Token: 0x04000408 RID: 1032
	public string Message;

	// Token: 0x04000409 RID: 1033
	public GameNotificationType NotificationType;
}
