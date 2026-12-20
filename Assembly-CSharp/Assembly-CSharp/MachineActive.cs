using System;
using UnityEngine.Serialization;

// Token: 0x0200015F RID: 351
public class MachineActive : MachineListener
{
	// Token: 0x0600052B RID: 1323 RVA: 0x000175F6 File Offset: 0x000157F6
	public override InteractiveObject GetInteractiveObj()
	{
		return this.InteractiveObject;
	}

	// Token: 0x04000467 RID: 1127
	[FormerlySerializedAs("interactiveObject")]
	public InteractiveObject InteractiveObject;
}
