using System;
using UnityEngine;

// Token: 0x02000149 RID: 329
[AddComponentMenu("Interactivity/Machine Actions/MA Set Machine State")]
public class MASetMachineState : ListenerAction
{
	// Token: 0x0400042D RID: 1069
	public BaseMachine Machine;

	// Token: 0x0400042E RID: 1070
	public byte State;

	// Token: 0x0400042F RID: 1071
	public int TargetMachineID;
}
