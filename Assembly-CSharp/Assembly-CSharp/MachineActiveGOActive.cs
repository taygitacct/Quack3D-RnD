using System;
using UnityEngine;

// Token: 0x02000162 RID: 354
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active GO Active")]
public class MachineActiveGOActive : MachineActive
{
	// Token: 0x06000535 RID: 1333 RVA: 0x00017794 File Offset: 0x00015994
	public void Start()
	{
		try
		{
			this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
			base.TargetTransform.gameObject.SetActive(this.InteractiveObject.IsActive);
		}
		catch (Exception innerException)
		{
			Debug.LogException(new Exception("AQ3DException-> [GameObject:" + this.GetPath() + "]", innerException), base.gameObject);
		}
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x00017810 File Offset: 0x00015A10
	private void OnMachineActiveUpdated(bool active)
	{
		base.TargetTransform.gameObject.SetActive(this.InteractiveObject.IsActive);
	}
}
