using System;
using UnityEngine;

// Token: 0x0200019C RID: 412
[AddComponentMenu("Interactivity/Machines/Parent Machine")]
public class ParentMachine : CollideMachine
{
	// Token: 0x060006C1 RID: 1729 RVA: 0x000214CD File Offset: 0x0001F6CD
	private void Start()
	{
		this.target = new GameObject();
		this.target.name = "ParentTarget";
		this.target.transform.parent = base.transform;
	}

	// Token: 0x060006C2 RID: 1730 RVA: 0x00021500 File Offset: 0x0001F700
	public override void OnDestroy()
	{
		base.OnDestroy();
		Player me = Entities.Instance.me;
		EntityController entityController = (me != null) ? me.entitycontroller : null;
		if (entityController != null && entityController.transform.parent == this.target.transform)
		{
			entityController.transform.parent = entityController.originalParent;
		}
	}

	// Token: 0x060006C3 RID: 1731 RVA: 0x00021564 File Offset: 0x0001F764
	public override void OnTriggerEnter(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null)
		{
			other.transform.parent = this.target.transform;
			if (component.Entity.isMe)
			{
				((ClientMovementController)Entities.Instance.me.moveController).BroadcastMovement(true, false, false);
				AEC.getInstance().sendRequest(new RequestMachineCollision(this.ID, this.isDb));
				return;
			}
		}
		else if (other.gameObject.GetComponent<PetMovementController>() != null)
		{
			other.transform.parent = this.target.transform;
		}
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x0002160C File Offset: 0x0001F80C
	public override void OnTriggerExit(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null)
		{
			other.transform.parent = component.originalParent;
			if (component.Entity.isMe)
			{
				((ClientMovementController)Entities.Instance.me.moveController).BroadcastMovement(true, false, false);
				AEC.getInstance().sendRequest(new RequestMachineCollision(this.ID, this.isDb));
				return;
			}
		}
		else
		{
			PetMovementController component2 = other.gameObject.GetComponent<PetMovementController>();
			if (component2 != null)
			{
				other.transform.parent = component2.originalParent;
			}
		}
	}

	// Token: 0x04000588 RID: 1416
	public float velocityThreshold;

	// Token: 0x04000589 RID: 1417
	private GameObject target;
}
