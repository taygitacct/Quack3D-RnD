using System;
using UnityEngine;

// Token: 0x0200017C RID: 380
[AddComponentMenu("Interactivity/Machine Listeners/Machine State GO Inactive")]
public class MachineStateGOInactive : MachineState
{
	// Token: 0x060005DE RID: 1502 RVA: 0x0001B1EF File Offset: 0x000193EF
	private void Start()
	{
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineStateUpdate(this.InteractiveObject.State);
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x0001B219 File Offset: 0x00019419
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x060005E0 RID: 1504 RVA: 0x0001B232 File Offset: 0x00019432
	private void OnMachineStateUpdate(byte state)
	{
		base.TargetTransform.gameObject.SetActive(state == this.State);
	}
}
