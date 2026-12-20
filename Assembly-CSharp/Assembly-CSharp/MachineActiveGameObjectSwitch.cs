using System;
using UnityEngine;

// Token: 0x02000164 RID: 356
public class MachineActiveGameObjectSwitch : MachineActive
{
	// Token: 0x0600053B RID: 1339 RVA: 0x00017894 File Offset: 0x00015A94
	public void Start()
	{
		try
		{
			this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
			this.OnMachineActiveUpdated(this.InteractiveObject.IsActive);
		}
		catch (Exception innerException)
		{
			Debug.LogException(new Exception("AQ3DException-> [GameObject:" + this.GetPath() + "]", innerException), base.gameObject);
		}
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x00017904 File Offset: 0x00015B04
	private void OnMachineActiveUpdated(bool active)
	{
		if (this.GameObjectToShowWhenMachineIsInactive == null || this.GameObjectToShowWhenMachineIsActive == null)
		{
			Debug.LogError("ERROR: Active or inactive gameobject was null. Both need to be defined to use MachineActiveRenderersSwitched.");
			return;
		}
		if (active)
		{
			this.GameObjectToShowWhenMachineIsActive.SetActive(true);
			this.GameObjectToShowWhenMachineIsInactive.SetActive(false);
			return;
		}
		this.GameObjectToShowWhenMachineIsActive.SetActive(false);
		this.GameObjectToShowWhenMachineIsInactive.SetActive(true);
	}

	// Token: 0x0400046C RID: 1132
	public GameObject GameObjectToShowWhenMachineIsInactive;

	// Token: 0x0400046D RID: 1133
	public GameObject GameObjectToShowWhenMachineIsActive;
}
