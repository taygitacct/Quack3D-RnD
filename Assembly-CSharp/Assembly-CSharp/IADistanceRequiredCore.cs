using System;

// Token: 0x02000072 RID: 114
internal class IADistanceRequiredCore : IARequiredCore
{
	// Token: 0x17000038 RID: 56
	// (set) Token: 0x0600029F RID: 671 RVA: 0x00010B44 File Offset: 0x0000ED44
	private bool setWithinDistance
	{
		set
		{
			if (this.withinDistance != value)
			{
				this.withinDistance = value;
				base.OnRequirementUpdate();
			}
		}
	}

	// Token: 0x04000214 RID: 532
	public float Distance = 7f;

	// Token: 0x04000215 RID: 533
	private bool withinDistance;
}
