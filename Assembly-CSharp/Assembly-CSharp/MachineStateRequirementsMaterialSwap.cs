using System;
using UnityEngine;

// Token: 0x02000188 RID: 392
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Requirements Material Swap")]
public class MachineStateRequirementsMaterialSwap : MachineState
{
	// Token: 0x06000626 RID: 1574 RVA: 0x0001C3B0 File Offset: 0x0001A5B0
	private void Start()
	{
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
		this.UpdateMaterial((int)this.InteractiveObject.State, this.InteractiveObject.IsActive);
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x0001C407 File Offset: 0x0001A607
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdated;
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x0001C437 File Offset: 0x0001A637
	private void OnMachineStateUpdate(byte state)
	{
		this.UpdateMaterial((int)this.InteractiveObject.State, this.InteractiveObject.IsActive);
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x0001C455 File Offset: 0x0001A655
	private void OnMachineActiveUpdated(bool enabled)
	{
		this.UpdateMaterial((int)this.InteractiveObject.State, this.InteractiveObject.IsActive);
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x0001C474 File Offset: 0x0001A674
	private void UpdateMaterial(int state, bool isActive)
	{
		if (state == (int)this.State)
		{
			base.TargetTransform.GetComponent<Renderer>().sharedMaterial = this.MatTriggered;
			return;
		}
		if (isActive)
		{
			base.TargetTransform.GetComponent<Renderer>().sharedMaterial = this.MatInteractive;
			return;
		}
		base.TargetTransform.GetComponent<Renderer>().sharedMaterial = this.MatDefault;
	}

	// Token: 0x04000511 RID: 1297
	public Material MatDefault;

	// Token: 0x04000512 RID: 1298
	public Material MatInteractive;

	// Token: 0x04000513 RID: 1299
	public Material MatTriggered;
}
