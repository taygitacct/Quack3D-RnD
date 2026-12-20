using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001B3 RID: 435
public class NPCEvent : MonoBehaviour
{
	// Token: 0x04000609 RID: 1545
	public int ID;

	// Token: 0x0400060A RID: 1546
	public NPCEventType Type;

	// Token: 0x0400060B RID: 1547
	public int SpellID;

	// Token: 0x0400060C RID: 1548
	public int PathNodeID;

	// Token: 0x0400060D RID: 1549
	public float HealthPercent;

	// Token: 0x0400060E RID: 1550
	public List<MachineAction> Actions;
}
