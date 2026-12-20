using System;

// Token: 0x020002FA RID: 762
public class EntityAnimation
{
	// Token: 0x0400120E RID: 4622
	public string name;

	// Token: 0x0400120F RID: 4623
	public bool blockMovement;

	// Token: 0x04001210 RID: 4624
	public bool isCancellableByMovement;

	// Token: 0x04001211 RID: 4625
	public int priority;

	// Token: 0x04001212 RID: 4626
	public bool ignorePriority;

	// Token: 0x04001213 RID: 4627
	public float crossfadeSpeed = 0.1f;

	// Token: 0x04001214 RID: 4628
	public float length;

	// Token: 0x04001215 RID: 4629
	public bool canMix;

	// Token: 0x04001216 RID: 4630
	public int layer = -1;

	// Token: 0x04001217 RID: 4631
	public float normalizedTime;

	// Token: 0x04001218 RID: 4632
	public EntityAnimation.Type animationType;

	// Token: 0x02000ABC RID: 2748
	public enum Type
	{
		// Token: 0x04004353 RID: 17235
		DEFAULT,
		// Token: 0x04004354 RID: 17236
		SHEATHING,
		// Token: 0x04004355 RID: 17237
		UNSHEATHING
	}
}
