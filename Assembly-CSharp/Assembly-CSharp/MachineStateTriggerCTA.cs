using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200018D RID: 397
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Trigger CTA")]
public class MachineStateTriggerCTA : MachineState
{
	// Token: 0x06000658 RID: 1624 RVA: 0x0001D40B File Offset: 0x0001B60B
	private void Start()
	{
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x0001D424 File Offset: 0x0001B624
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0001D440 File Offset: 0x0001B640
	private void OnMachineStateUpdate(byte state)
	{
		if (state == this.State)
		{
			foreach (ClientTriggerAction clientTriggerAction in this.Actions)
			{
				clientTriggerAction.Execute();
			}
		}
	}

	// Token: 0x04000530 RID: 1328
	public List<ClientTriggerAction> Actions;

	// Token: 0x04000531 RID: 1329
	private Transform targetGO;

	// Token: 0x04000532 RID: 1330
	private bool highlighted;

	// Token: 0x04000533 RID: 1331
	public float Range;
}
