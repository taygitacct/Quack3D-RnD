using System;

// Token: 0x0200035E RID: 862
public class AEBoxCollider : AECollider
{
	// Token: 0x06001D2E RID: 7470 RVA: 0x000B6AE8 File Offset: 0x000B4CE8
	public AEBoxCollider()
	{
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x000B6B06 File Offset: 0x000B4D06
	public AEBoxCollider(AEVector3 center, AEVector3 size, AEQuaternion rotation) : base(center)
	{
		this.Size = size;
		this.Rotation = rotation;
	}

	// Token: 0x04001669 RID: 5737
	public AEVector3 Size = new AEVector3();

	// Token: 0x0400166A RID: 5738
	public AEQuaternion Rotation = new AEQuaternion();
}
