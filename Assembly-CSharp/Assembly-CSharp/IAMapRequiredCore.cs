using System;

// Token: 0x02000078 RID: 120
public class IAMapRequiredCore : IARequiredCore
{
	// Token: 0x060002B3 RID: 691 RVA: 0x00010FDC File Offset: 0x0000F1DC
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = Game.Instance.AreaData.id == this.MapID;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x04000223 RID: 547
	public int MapID;

	// Token: 0x04000224 RID: 548
	public bool Not;
}
