using System;
using UnityEngine;

// Token: 0x02000179 RID: 377
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Component Disable")]
public class MachineStateComponentDisable : MachineState
{
	// Token: 0x060005D2 RID: 1490 RVA: 0x0001AF9C File Offset: 0x0001919C
	private void Start()
	{
		try
		{
			this.InteractiveObject.StateUpdated += this.OnMachineStateUpdated;
			this.OnMachineStateUpdated(this.InteractiveObject.State);
		}
		catch (Exception innerException)
		{
			Debug.LogException(new Exception("AQ3DException-> [GameObject:" + this.GetPath() + "]", innerException));
		}
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x0001B008 File Offset: 0x00019208
	private void OnValidate()
	{
		this.componentType = ((this.Component == null) ? null : this.Component.GetType().ToString());
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x0001B031 File Offset: 0x00019231
	private void OnMachineStateUpdated(byte state)
	{
		if (this.componentType != null)
		{
			((MonoBehaviour)base.TargetTransform.GetComponent(this.componentType)).enabled = (state != this.State);
		}
	}

	// Token: 0x040004DB RID: 1243
	public MonoBehaviour Component;

	// Token: 0x040004DC RID: 1244
	[SerializeField]
	[HideInInspector]
	private string componentType;
}
