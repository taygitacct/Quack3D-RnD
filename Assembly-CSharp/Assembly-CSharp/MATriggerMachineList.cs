using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200015C RID: 348
[AddComponentMenu("Interactivity/Machine Actions/MA Trigger Machine List")]
public class MATriggerMachineList : ListenerAction
{
	// Token: 0x0400045B RID: 1115
	public List<BaseMachine> Machines;

	// Token: 0x0400045C RID: 1116
	public bool checkRequirement;
}
