using System;
using UnityEngine;

// Token: 0x02000109 RID: 265
[AddComponentMenu("Interactivity/Requirements/IA NPC Health Comparison")]
public class IANPCHealthComparison : InteractionRequirement
{
	// Token: 0x04000368 RID: 872
	public NPCSpawn first;

	// Token: 0x04000369 RID: 873
	public NPCSpawn second;

	// Token: 0x0400036A RID: 874
	public ComparisonType comparisonType;
}
