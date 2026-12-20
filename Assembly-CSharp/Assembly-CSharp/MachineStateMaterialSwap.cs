using System;
using UnityEngine;

// Token: 0x02000180 RID: 384
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Material Swap")]
public class MachineStateMaterialSwap : MachineState
{
	// Token: 0x060005F6 RID: 1526 RVA: 0x0001B7CD File Offset: 0x000199CD
	private void Start()
	{
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineStateUpdate(this.InteractiveObject.State);
	}

	// Token: 0x060005F7 RID: 1527 RVA: 0x0001B7F7 File Offset: 0x000199F7
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x060005F8 RID: 1528 RVA: 0x0001B810 File Offset: 0x00019A10
	private void OnMachineStateUpdate(byte state)
	{
		base.TargetTransform.GetComponent<Renderer>().sharedMaterial = ((state == 1) ? this.MatActive : this.MatInactive);
	}

	// Token: 0x040004F2 RID: 1266
	[Comment("State does not affect this script.")]
	public Material MatInactive;

	// Token: 0x040004F3 RID: 1267
	public Material MatActive;
}
