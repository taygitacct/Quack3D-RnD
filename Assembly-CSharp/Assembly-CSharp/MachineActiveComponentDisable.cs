using System;
using UnityEngine;

// Token: 0x02000160 RID: 352
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Component Disable")]
public class MachineActiveComponentDisable : MachineActive
{
	// Token: 0x0600052D RID: 1325 RVA: 0x00017608 File Offset: 0x00015808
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

	// Token: 0x0600052E RID: 1326 RVA: 0x00017674 File Offset: 0x00015874
	private void OnMachineActiveUpdated(bool active)
	{
		if (this.componentType != null)
		{
			((MonoBehaviour)base.TargetTransform.GetComponent(this.componentType)).enabled = !active;
		}
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x0001769D File Offset: 0x0001589D
	private void OnValidate()
	{
		this.componentType = ((this.Component == null) ? null : this.Component.GetType().ToString());
	}

	// Token: 0x04000468 RID: 1128
	public MonoBehaviour Component;

	// Token: 0x04000469 RID: 1129
	[SerializeField]
	[HideInInspector]
	private string componentType;
}
