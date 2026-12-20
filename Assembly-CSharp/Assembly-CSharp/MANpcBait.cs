using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200013B RID: 315
[AddComponentMenu("Interactivity/Machine Actions/MA NPC Bait")]
public class MANpcBait : CompletionAction
{
	// Token: 0x040003FB RID: 1019
	public NPCSpawn baitSpawn;

	// Token: 0x040003FC RID: 1020
	public float baitDuration;

	// Token: 0x040003FD RID: 1021
	public float baitDistance;

	// Token: 0x040003FE RID: 1022
	public Entity.Reaction initialReaction;

	// Token: 0x040003FF RID: 1023
	public string targetAnimation;

	// Token: 0x04000400 RID: 1024
	public float targetAnimationDuration;

	// Token: 0x04000401 RID: 1025
	public Entity.Reaction targetReaction;

	// Token: 0x04000402 RID: 1026
	public NPCPathNodeMoveSpeed targetMoveSpeed;

	// Token: 0x04000403 RID: 1027
	public List<NPCSpawn> targetSpawns;
}
