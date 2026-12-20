using System;
using UnityEngine;

// Token: 0x0200017B RID: 379
[AddComponentMenu("Interactivity/Machine Listeners/Machine State GO Active")]
public class MachineStateGOActive : MachineState
{
	// Token: 0x060005DA RID: 1498 RVA: 0x0001B138 File Offset: 0x00019338
	private void Start()
	{
		if (this.InteractiveObject != null)
		{
			this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		}
		if (this.InteractiveObject != null)
		{
			this.OnMachineStateUpdate(this.InteractiveObject.State);
		}
	}

	// Token: 0x060005DB RID: 1499 RVA: 0x0001B189 File Offset: 0x00019389
	private void OnDestroy()
	{
		if (this.InteractiveObject != null)
		{
			this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
		}
	}

	// Token: 0x060005DC RID: 1500 RVA: 0x0001B1B0 File Offset: 0x000193B0
	private void OnMachineStateUpdate(byte state)
	{
		if (base.TargetTransform != null)
		{
			base.TargetTransform.gameObject.SetActive(state != this.State);
			return;
		}
		Debug.LogError("TargetTransform on MachineListener was null");
	}
}
