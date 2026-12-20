using System;
using UnityEngine;

// Token: 0x02000152 RID: 338
[AddComponentMenu("Interactivity/Machine Actions/MA Set NPC State")]
public class MASetNPCState : ListenerAction
{
	// Token: 0x04000447 RID: 1095
	[HideInInspector]
	public int NPCSpawnID;

	// Token: 0x04000448 RID: 1096
	public NPCSpawn NPCSpawn;

	// Token: 0x04000449 RID: 1097
	public byte State;
}
