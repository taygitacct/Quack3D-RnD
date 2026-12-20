using System;

// Token: 0x02000362 RID: 866
public class AEMeshCollider : AECollider
{
	// Token: 0x04001681 RID: 5761
	public AEVector3[] vertices;

	// Token: 0x04001682 RID: 5762
	public AEVector3[] normals;

	// Token: 0x04001683 RID: 5763
	public int[] triangles;

	// Token: 0x04001684 RID: 5764
	public AEQuaternion rotation = new AEQuaternion();
}
