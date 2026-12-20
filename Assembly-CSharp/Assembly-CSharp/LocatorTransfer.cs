using System;
using System.Collections.Generic;

// Token: 0x02000317 RID: 791
public class LocatorTransfer
{
	// Token: 0x040013B7 RID: 5047
	public string UniqueID;

	// Token: 0x040013B8 RID: 5048
	public int AreaID;

	// Token: 0x040013B9 RID: 5049
	public int CellID;

	// Token: 0x040013BA RID: 5050
	public int SpawnID;

	// Token: 0x040013BB RID: 5051
	public List<int> Areas = new List<int>();

	// Token: 0x040013BC RID: 5052
	public AEBoxCollider obb;
}
