using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000190 RID: 400
public abstract class CollideMachine : InteractiveMachine
{
	// Token: 0x0600067A RID: 1658 RVA: 0x0001DB89 File Offset: 0x0001BD89
	public virtual void OnTriggerEnter(Collider other)
	{
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0001DB8B File Offset: 0x0001BD8B
	public virtual void OnTriggerExit(Collider other)
	{
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x0001DB8D File Offset: 0x0001BD8D
	public virtual void OnTriggerStay(Collider other)
	{
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x0001DB90 File Offset: 0x0001BD90
	public virtual void TriggerCTActionEnter()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x0001DBE0 File Offset: 0x0001BDE0
	public virtual void TriggerCTActionExit()
	{
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x0001DBE4 File Offset: 0x0001BDE4
	public virtual void TriggerCTActionStay()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0001DC34 File Offset: 0x0001BE34
	protected bool CanCollide()
	{
		return Entities.Instance.me.serverState != Entity.State.Dead;
	}

	// Token: 0x0400053F RID: 1343
	public EntityCollision entityCollision;

	// Token: 0x04000540 RID: 1344
	public List<NPCSpawn> collisionTargets = new List<NPCSpawn>();

	// Token: 0x04000541 RID: 1345
	public bool isDb;
}
