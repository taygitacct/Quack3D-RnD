using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003C9 RID: 969
public class MovementListener : MonoBehaviour
{
	// Token: 0x06001F74 RID: 8052 RVA: 0x000C13D1 File Offset: 0x000BF5D1
	private void Start()
	{
		Entities.Instance.me.moveController.Moved += this.OnMoved;
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x000C13F4 File Offset: 0x000BF5F4
	private void OnMoved()
	{
		Entities.Instance.me.moveController.Moved -= this.OnMoved;
		foreach (ClientTriggerAction clientTriggerAction in this.CTAs)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x06001F76 RID: 8054 RVA: 0x000C1464 File Offset: 0x000BF664
	private void OnDestroy()
	{
		if (Entities.Instance != null)
		{
			Entities.Instance.me.moveController.Moved -= this.OnMoved;
		}
	}

	// Token: 0x040018B0 RID: 6320
	public List<ClientTriggerAction> CTAs = new List<ClientTriggerAction>();
}
