using System;
using UnityEngine;

// Token: 0x02000138 RID: 312
[AddComponentMenu("Interactivity/Machine Actions/MA Give Item")]
public class MAGiveItem : MachineAction
{
	// Token: 0x040003F2 RID: 1010
	public int ItemID;

	// Token: 0x040003F3 RID: 1011
	public int Quantity;

	// Token: 0x040003F4 RID: 1012
	public bool AutoEquip;
}
