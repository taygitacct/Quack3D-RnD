using System;
using System.Collections.Generic;

// Token: 0x020003E6 RID: 998
public class ComNPCMeta
{
	// Token: 0x040019ED RID: 6637
	public int SpawnListNpcID;

	// Token: 0x040019EE RID: 6638
	public int NPCID;

	// Token: 0x040019EF RID: 6639
	public int Level;

	// Token: 0x040019F0 RID: 6640
	public string NameOverride;

	// Token: 0x040019F1 RID: 6641
	public float Rate;

	// Token: 0x040019F2 RID: 6642
	public List<int> ApopIDs = new List<int>();

	// Token: 0x040019F3 RID: 6643
	public Dictionary<string, string> AnimationOverrides = new Dictionary<string, string>();

	// Token: 0x040019F4 RID: 6644
	public int TeamID;

	// Token: 0x040019F5 RID: 6645
	public int? ReactionOverride;
}
