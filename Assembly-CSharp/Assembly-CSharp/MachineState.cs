using System;
using UnityEngine.Serialization;

// Token: 0x02000178 RID: 376
public class MachineState : MachineListener
{
	// Token: 0x060005D0 RID: 1488 RVA: 0x0001AF8C File Offset: 0x0001918C
	public override InteractiveObject GetInteractiveObj()
	{
		return this.InteractiveObject;
	}

	// Token: 0x040004D9 RID: 1241
	[FormerlySerializedAs("Machine")]
	public InteractiveObject InteractiveObject;

	// Token: 0x040004DA RID: 1242
	public byte State;
}
