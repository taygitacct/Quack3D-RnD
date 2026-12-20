using System;
using UnityEngine;

// Token: 0x0200014C RID: 332
[AddComponentMenu("Interactivity/Machine Actions/MA Set NPC Level")]
public class MASetNPCLevel : ListenerAction
{
	// Token: 0x04000434 RID: 1076
	[HideInInspector]
	public int NPCSpawnID;

	// Token: 0x04000435 RID: 1077
	public NPCSpawn NPCSpawn;

	// Token: 0x04000436 RID: 1078
	public int level;
}
