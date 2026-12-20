using System;

// Token: 0x02000090 RID: 144
public class IAUserRequiredCore : IARequiredCore
{
	// Token: 0x060002F6 RID: 758 RVA: 0x00011B94 File Offset: 0x0000FD94
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = this.UserID == myPlayerData.UserID;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0400025F RID: 607
	public int UserID;

	// Token: 0x04000260 RID: 608
	public bool Not;
}
