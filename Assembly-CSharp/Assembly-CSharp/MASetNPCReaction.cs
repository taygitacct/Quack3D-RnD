using System;
using UnityEngine;

// Token: 0x02000150 RID: 336
[AddComponentMenu("Interactivity/Machine Actions/MA Set NPC Reaction")]
public class MASetNPCReaction : ListenerAction
{
	// Token: 0x04000440 RID: 1088
	[HideInInspector]
	public int NPCSpawnID;

	// Token: 0x04000441 RID: 1089
	public NPCSpawn NPCSpawn;

	// Token: 0x04000442 RID: 1090
	public Entity.Reaction Reaction;

	// Token: 0x04000443 RID: 1091
	public bool setAll;
}
