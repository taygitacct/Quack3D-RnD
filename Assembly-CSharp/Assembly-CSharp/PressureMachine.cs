using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200019D RID: 413
[AddComponentMenu("Interactivity/Machines/Pressure Machine")]
public class PressureMachine : CollideTriggerMachine
{
	// Token: 0x060006C6 RID: 1734 RVA: 0x000216B2 File Offset: 0x0001F8B2
	public void LoadExitAndStayActionDBData(string jsonExitActions, string jsonExitCTActions, string jsonStayActions, string jsonStayCTActions)
	{
		base.LoadActions(jsonExitActions, this.exitActions);
		base.LoadCTActions(jsonExitCTActions, this.exitCTActions);
		base.LoadActions(jsonStayActions, this.stayActions);
		base.LoadCTActions(jsonStayCTActions, this.stayCTActions);
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x000216EC File Offset: 0x0001F8EC
	public override void OnTriggerStay(Collider other)
	{
		if (base.CanCollide() && other.gameObject.layer == Layers.PLAYER_ME)
		{
			this.elapsed += Time.deltaTime;
			if (this.elapsed >= this.stayDuration)
			{
				((ClientMovementController)Entities.Instance.me.moveController).BroadcastMovement(true, false, false);
				this.elapsed = 0f;
			}
		}
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x0002175C File Offset: 0x0001F95C
	public override void TriggerCTActionExit()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.exitCTActions)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x000217AC File Offset: 0x0001F9AC
	public override void TriggerCTActionStay()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.stayCTActions)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x0400058A RID: 1418
	public List<MachineAction> exitActions;

	// Token: 0x0400058B RID: 1419
	public List<ClientTriggerAction> exitCTActions;

	// Token: 0x0400058C RID: 1420
	public List<MachineAction> stayActions;

	// Token: 0x0400058D RID: 1421
	public List<ClientTriggerAction> stayCTActions;

	// Token: 0x0400058E RID: 1422
	public float stayDuration;

	// Token: 0x0400058F RID: 1423
	public bool stayTriggerOnce;

	// Token: 0x04000590 RID: 1424
	public int targetCount;

	// Token: 0x04000591 RID: 1425
	private float elapsed;
}
