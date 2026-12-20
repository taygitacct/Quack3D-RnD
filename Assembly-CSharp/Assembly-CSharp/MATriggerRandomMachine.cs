using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200015D RID: 349
[AddComponentMenu("Interactivity/Machine Actions/MA Trigger Random Machine")]
public class MATriggerRandomMachine : ListenerAction
{
	// Token: 0x0400045D RID: 1117
	public List<BaseMachine> machines;

	// Token: 0x0400045E RID: 1118
	public bool checkRequirement;

	// Token: 0x0400045F RID: 1119
	public bool excludeTriggered;

	// Token: 0x04000460 RID: 1120
	public float minDelayPerTrigger;

	// Token: 0x04000461 RID: 1121
	public float maxDelayPerTrigger;

	// Token: 0x04000462 RID: 1122
	public int count;
}
