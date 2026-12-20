using System;

// Token: 0x020001BD RID: 445
public class NPCPathNode : NonStatic
{
	// Token: 0x04000652 RID: 1618
	public NPCPathNodeMoveSpeed Speed;

	// Token: 0x04000653 RID: 1619
	public bool UseRotation;

	// Token: 0x04000654 RID: 1620
	public string Animations;

	// Token: 0x04000655 RID: 1621
	public bool SequentialAnimations;

	// Token: 0x04000656 RID: 1622
	public float MinTime = 10f;

	// Token: 0x04000657 RID: 1623
	public float MaxTime = 25f;
}
