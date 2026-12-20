using System;
using UnityEngine;

// Token: 0x020001C1 RID: 449
public class PhysicsAddExplosionForce : MonoBehaviour
{
	// Token: 0x060007A1 RID: 1953 RVA: 0x00026088 File Offset: 0x00024288
	private void Start()
	{
		Rigidbody[] componentsInChildren = base.GetComponentsInChildren<Rigidbody>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].AddExplosionForce(this.force, this.forcePosition.position, this.radius, this.upwardsModifier, this.mode);
		}
	}

	// Token: 0x04000674 RID: 1652
	public Transform forcePosition;

	// Token: 0x04000675 RID: 1653
	public float force;

	// Token: 0x04000676 RID: 1654
	public float radius;

	// Token: 0x04000677 RID: 1655
	public float upwardsModifier;

	// Token: 0x04000678 RID: 1656
	public ForceMode mode;
}
