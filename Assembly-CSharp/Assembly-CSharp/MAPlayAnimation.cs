using System;
using UnityEngine;

// Token: 0x0200013F RID: 319
[AddComponentMenu("Interactivity/Machine Actions/MA Play Animation")]
public class MAPlayAnimation : ListenerAction
{
	// Token: 0x0400040C RID: 1036
	public MAPlayAnimation.Target target;

	// Token: 0x0400040D RID: 1037
	public AnimationType[] animations;

	// Token: 0x0400040E RID: 1038
	public NPCSpawn npcSpawn;

	// Token: 0x0400040F RID: 1039
	public float crossfadeDuration;

	// Token: 0x04000410 RID: 1040
	public int layer;

	// Token: 0x04000411 RID: 1041
	public float normalizedTime;

	// Token: 0x04000412 RID: 1042
	public bool onlyUser;

	// Token: 0x02000912 RID: 2322
	public enum Target
	{
		// Token: 0x04003BFA RID: 15354
		Everyone,
		// Token: 0x04003BFB RID: 15355
		AllFriendlies,
		// Token: 0x04003BFC RID: 15356
		AllHostile,
		// Token: 0x04003BFD RID: 15357
		AllPlayers,
		// Token: 0x04003BFE RID: 15358
		TargetNPC,
		// Token: 0x04003BFF RID: 15359
		Self
	}
}
