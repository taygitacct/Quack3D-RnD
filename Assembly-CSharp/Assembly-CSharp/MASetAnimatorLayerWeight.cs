using System;
using UnityEngine;

// Token: 0x02000144 RID: 324
[AddComponentMenu("Interactivity/Machine Actions/MA Set Animator Layer Weight")]
public class MASetAnimatorLayerWeight : ListenerAction
{
	// Token: 0x0400041C RID: 1052
	public NPCSpawn npcSpawn;

	// Token: 0x0400041D RID: 1053
	public int layerID;

	// Token: 0x0400041E RID: 1054
	public float crossfade;

	// Token: 0x0400041F RID: 1055
	public float weight;
}
