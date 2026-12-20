using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000269 RID: 617
public class CameraListener : MonoBehaviour
{
	// Token: 0x06001066 RID: 4198 RVA: 0x0005FD61 File Offset: 0x0005DF61
	private void Start()
	{
		Game.Instance.camController.CameraMoved += this.OnCameraMoved;
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x0005FD80 File Offset: 0x0005DF80
	private void OnCameraMoved()
	{
		Game.Instance.camController.CameraMoved -= this.OnCameraMoved;
		foreach (ClientTriggerAction clientTriggerAction in this.CTAs)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x0005FDEC File Offset: 0x0005DFEC
	private void OnDestroy()
	{
		if (Game.Instance != null)
		{
			Game.Instance.camController.CameraMoved -= this.OnCameraMoved;
		}
	}

	// Token: 0x04000C15 RID: 3093
	public List<ClientTriggerAction> CTAs = new List<ClientTriggerAction>();
}
