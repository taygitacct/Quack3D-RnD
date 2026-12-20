using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200014A RID: 330
[AddComponentMenu("Interactivity/Machine Actions/MA Set Machine State")]
public class MASetMachineStateList : ListenerAction
{
	// Token: 0x04000430 RID: 1072
	public byte state;

	// Token: 0x04000431 RID: 1073
	public List<BaseMachine> machines;
}
