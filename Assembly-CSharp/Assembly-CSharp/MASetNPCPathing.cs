using System;
using UnityEngine;

// Token: 0x0200014E RID: 334
[AddComponentMenu("Interactivity/Machine Actions/MA Set NPC Pathing")]
public class MASetNPCPathing : ListenerAction
{
	// Token: 0x0400043A RID: 1082
	[HideInInspector]
	public int NPCSpawnID;

	// Token: 0x0400043B RID: 1083
	public NPCSpawn spawn;

	// Token: 0x0400043C RID: 1084
	public bool pathingActive;

	// Token: 0x0400043D RID: 1085
	public float duration;
}
