using System;

// Token: 0x02000363 RID: 867
public class AEQuaternion
{
	// Token: 0x06001D36 RID: 7478 RVA: 0x000B6C43 File Offset: 0x000B4E43
	public AEQuaternion()
	{
	}

	// Token: 0x06001D37 RID: 7479 RVA: 0x000B6C4B File Offset: 0x000B4E4B
	public AEQuaternion(float x, float y, float z, float w)
	{
		this.X = x;
		this.Y = y;
		this.Z = z;
		this.W = w;
	}

	// Token: 0x04001685 RID: 5765
	public float X;

	// Token: 0x04001686 RID: 5766
	public float Y;

	// Token: 0x04001687 RID: 5767
	public float Z;

	// Token: 0x04001688 RID: 5768
	public float W;
}
