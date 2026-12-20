using System;
using UnityEngine;

// Token: 0x02000163 RID: 355
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active GO Inactive")]
public class MachineActiveGOInactive : MachineActive
{
	// Token: 0x06000538 RID: 1336 RVA: 0x00017835 File Offset: 0x00015A35
	private void Start()
	{
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
		base.TargetTransform.gameObject.SetActive(!this.InteractiveObject.IsActive);
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x0001786C File Offset: 0x00015A6C
	private void OnMachineActiveUpdated(bool active)
	{
		base.TargetTransform.gameObject.SetActive(!this.InteractiveObject.IsActive);
	}
}
