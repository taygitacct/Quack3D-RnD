using System;
using UnityEngine;

// Token: 0x0200014D RID: 333
[AddComponentMenu("Interactivity/Machine Actions/MA Set NPC Movement Behavior")]
public class MASetNPCMovementBehavior : ListenerAction
{
	// Token: 0x04000437 RID: 1079
	[HideInInspector]
	public int NPCSpawnID;

	// Token: 0x04000438 RID: 1080
	public NPCSpawn spawn;

	// Token: 0x04000439 RID: 1081
	public NPCMovementBehavior behavior;
}
