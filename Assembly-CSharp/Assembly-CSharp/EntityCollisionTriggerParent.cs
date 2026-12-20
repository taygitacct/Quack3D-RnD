using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000068 RID: 104
public class EntityCollisionTriggerParent : EntityCollisionTrigger
{
	// Token: 0x06000272 RID: 626 RVA: 0x000100B0 File Offset: 0x0000E2B0
	private void Start()
	{
		this.target = new GameObject();
		this.target.name = "ParentTarget";
		this.target.transform.parent = base.transform;
	}

	// Token: 0x06000273 RID: 627 RVA: 0x000100E4 File Offset: 0x0000E2E4
	private void OnTriggerEnter(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && base.CheckEntityCollision(component.Entity))
		{
			other.transform.parent = this.target.transform;
			this.entities.Add(component);
		}
	}

	// Token: 0x06000274 RID: 628 RVA: 0x00010138 File Offset: 0x0000E338
	private void OnTriggerExit(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && base.CheckEntityCollision(component.Entity))
		{
			other.transform.parent = component.originalParent;
			this.entities.Remove(component);
		}
	}

	// Token: 0x06000275 RID: 629 RVA: 0x00010188 File Offset: 0x0000E388
	private void OnDestroy()
	{
		foreach (EntityController entityController in this.entities)
		{
			if (entityController != null && entityController.transform.parent == this.target.transform)
			{
				entityController.transform.parent = entityController.originalParent;
			}
		}
	}

	// Token: 0x040001ED RID: 493
	private GameObject target;

	// Token: 0x040001EE RID: 494
	private List<EntityController> entities = new List<EntityController>();
}
