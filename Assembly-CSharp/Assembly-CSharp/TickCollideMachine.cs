using System;
using UnityEngine;

// Token: 0x020001A3 RID: 419
[AddComponentMenu("Interactivity/Machines/Tick Collide Machine")]
public class TickCollideMachine : CollideMachine
{
	// Token: 0x060006F1 RID: 1777 RVA: 0x00022674 File Offset: 0x00020874
	public override void OnTriggerEnter(Collider other)
	{
		if (base.CanCollide() && other.gameObject.layer == Layers.PLAYER_ME)
		{
			this.elapsed = 0f;
			((ClientMovementController)Entities.Instance.me.moveController).BroadcastMovement(true, false, false);
		}
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x000226C4 File Offset: 0x000208C4
	public override void OnTriggerStay(Collider other)
	{
		if (base.CanCollide() && other.gameObject.layer == Layers.PLAYER_ME)
		{
			this.elapsed += Time.deltaTime;
			if (this.elapsed >= this.TickRate)
			{
				((ClientMovementController)Entities.Instance.me.moveController).BroadcastMovement(true, false, false);
				this.elapsed = 0f;
			}
		}
	}

	// Token: 0x040005D0 RID: 1488
	public float TickRate;

	// Token: 0x040005D1 RID: 1489
	private float elapsed;
}
