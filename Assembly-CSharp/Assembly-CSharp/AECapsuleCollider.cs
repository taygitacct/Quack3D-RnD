using System;

// Token: 0x0200035F RID: 863
public class AECapsuleCollider : AECollider
{
	// Token: 0x06001D30 RID: 7472 RVA: 0x000B6B33 File Offset: 0x000B4D33
	public AECapsuleCollider()
	{
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x000B6B46 File Offset: 0x000B4D46
	public AECapsuleCollider(AEVector3 center, float radius, float height, AEQuaternion rotation) : base(center)
	{
		this.Radius = radius;
		this.Height = height;
		this.Rotation = rotation;
	}

	// Token: 0x0400166B RID: 5739
	public float Radius;

	// Token: 0x0400166C RID: 5740
	public float Height;

	// Token: 0x0400166D RID: 5741
	public AEQuaternion Rotation = new AEQuaternion();
}
