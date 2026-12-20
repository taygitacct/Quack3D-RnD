using System;
using UnityEngine;

// Token: 0x02000193 RID: 403
[AddComponentMenu("Interactivity/Machines/Collide Trigger Machine")]
public class CollideTriggerMachine : CollideMachine
{
	// Token: 0x06000682 RID: 1666 RVA: 0x0001DC60 File Offset: 0x0001BE60
	public override void OnTriggerEnter(Collider other)
	{
		if (base.CanCollide() && other.gameObject.layer == Layers.PLAYER_ME && this.collisionMode == CollisionMode.Enter)
		{
			((ClientMovementController)Entities.Instance.me.moveController).SendCollisionSync();
			AEC.getInstance().sendRequest(new RequestMachineCollision(this.ID, this.isDb));
			base.playSfx();
		}
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x0001DCCC File Offset: 0x0001BECC
	public override void OnTriggerExit(Collider other)
	{
		if (base.CanCollide() && other.gameObject.layer == Layers.PLAYER_ME && this.collisionMode == CollisionMode.Exit)
		{
			((ClientMovementController)Entities.Instance.me.moveController).SendCollisionSync();
			AEC.getInstance().sendRequest(new RequestMachineCollision(this.ID, this.isDb));
			base.playSfx();
		}
	}

	// Token: 0x04000549 RID: 1353
	public CollisionMode collisionMode;
}
