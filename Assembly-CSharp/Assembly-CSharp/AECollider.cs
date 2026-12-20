using System;

// Token: 0x02000360 RID: 864
public class AECollider
{
	// Token: 0x06001D32 RID: 7474 RVA: 0x000B6B70 File Offset: 0x000B4D70
	public AECollider()
	{
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x000B6B83 File Offset: 0x000B4D83
	public AECollider(AEVector3 center)
	{
		this.Center = center;
	}

	// Token: 0x0400166E RID: 5742
	public string Name;

	// Token: 0x0400166F RID: 5743
	public int ID;

	// Token: 0x04001670 RID: 5744
	public AEVector3 Center = new AEVector3();
}
