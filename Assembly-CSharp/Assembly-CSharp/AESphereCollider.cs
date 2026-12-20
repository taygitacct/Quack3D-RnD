using System;

// Token: 0x02000364 RID: 868
public class AESphereCollider : AECollider
{
	// Token: 0x06001D38 RID: 7480 RVA: 0x000B6C70 File Offset: 0x000B4E70
	public AESphereCollider()
	{
	}

	// Token: 0x06001D39 RID: 7481 RVA: 0x000B6C78 File Offset: 0x000B4E78
	public AESphereCollider(AEVector3 center, float radius) : base(center)
	{
		this.Radius = radius;
	}

	// Token: 0x04001689 RID: 5769
	public float Radius;
}
