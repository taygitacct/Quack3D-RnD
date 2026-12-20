using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000142 RID: 322
[AddComponentMenu("Interactivity/Machine Actions/MA Random Action")]
public class MARandomAction : ListenerAction
{
	// Token: 0x04000417 RID: 1047
	public List<MachineAction> Actions;

	// Token: 0x04000418 RID: 1048
	public List<int> Rates;

	// Token: 0x04000419 RID: 1049
	public bool Exclusive;
}
