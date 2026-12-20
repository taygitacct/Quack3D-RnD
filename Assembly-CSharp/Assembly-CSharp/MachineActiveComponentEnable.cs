using System;
using UnityEngine;

// Token: 0x02000161 RID: 353
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Component Enable")]
public class MachineActiveComponentEnable : MachineActive
{
	// Token: 0x06000531 RID: 1329 RVA: 0x000176D0 File Offset: 0x000158D0
	private void Start()
	{
		try
		{
			this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
			this.OnMachineActiveUpdated(this.InteractiveObject.IsActive);
		}
		catch (Exception innerException)
		{
			Debug.LogException(new Exception("AQ3DException-> [GameObject:" + this.GetPath() + "]", innerException));
		}
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x0001773C File Offset: 0x0001593C
	private void OnMachineActiveUpdated(bool active)
	{
		if (this.componentType != null)
		{
			((MonoBehaviour)base.TargetTransform.GetComponent(this.componentType)).enabled = active;
		}
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x00017762 File Offset: 0x00015962
	private void OnValidate()
	{
		this.componentType = ((this.Component == null) ? null : this.Component.GetType().ToString());
	}

	// Token: 0x0400046A RID: 1130
	public MonoBehaviour Component;

	// Token: 0x0400046B RID: 1131
	[SerializeField]
	[HideInInspector]
	private string componentType;
}
