using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000175 RID: 373
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Trigger CTA")]
public class MachineActiveTriggerCTA : MachineActive
{
	// Token: 0x060005B4 RID: 1460 RVA: 0x00019B6F File Offset: 0x00017D6F
	private void Start()
	{
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x00019B88 File Offset: 0x00017D88
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x00019BA4 File Offset: 0x00017DA4
	private void OnMachineActiveUpdate(bool active)
	{
		if (active)
		{
			foreach (ClientTriggerAction clientTriggerAction in this.Actions)
			{
				clientTriggerAction.Execute();
			}
		}
	}

	// Token: 0x040004BF RID: 1215
	public List<ClientTriggerAction> Actions;

	// Token: 0x040004C0 RID: 1216
	public float Range;

	// Token: 0x040004C1 RID: 1217
	private Transform targetGO;

	// Token: 0x040004C2 RID: 1218
	private bool highlighted;
}
