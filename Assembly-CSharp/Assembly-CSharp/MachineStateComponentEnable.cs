using System;
using UnityEngine;

// Token: 0x0200017A RID: 378
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Component Enable")]
public class MachineStateComponentEnable : MachineState
{
	// Token: 0x060005D6 RID: 1494 RVA: 0x0001B06C File Offset: 0x0001926C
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

	// Token: 0x060005D7 RID: 1495 RVA: 0x0001B0D8 File Offset: 0x000192D8
	private void OnValidate()
	{
		this.componentType = ((this.Component == null) ? null : this.Component.GetType().ToString());
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x0001B101 File Offset: 0x00019301
	private void OnMachineStateUpdated(byte state)
	{
		if (this.componentType != null)
		{
			((MonoBehaviour)base.TargetTransform.GetComponent(this.componentType)).enabled = (state == this.State);
		}
	}

	// Token: 0x040004DD RID: 1245
	public MonoBehaviour Component;

	// Token: 0x040004DE RID: 1246
	[SerializeField]
	[HideInInspector]
	private string componentType;
}
