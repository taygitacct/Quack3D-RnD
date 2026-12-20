using System;
using UnityEngine;

// Token: 0x02000151 RID: 337
[AddComponentMenu("Interactivity/Machine Actions/MA Set NPC Regeneration")]
public class MASetNPCRegeneration : ListenerAction
{
	// Token: 0x04000444 RID: 1092
	[HideInInspector]
	public int NPCSpawnID;

	// Token: 0x04000445 RID: 1093
	public NPCSpawn NPCSpawn;

	// Token: 0x04000446 RID: 1094
	public bool allowRegeneration;
}
