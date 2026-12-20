using System;

namespace PigeonCoopToolkit.Utillities
{
	// Token: 0x0200082E RID: 2094
	[Serializable]
	public class Range
	{
		// Token: 0x0600399F RID: 14751 RVA: 0x0018B556 File Offset: 0x00189756
		public bool WithinRange(float value)
		{
			return this.Min <= value && this.Max >= value;
		}

		// Token: 0x040038E1 RID: 14561
		public float Min;

		// Token: 0x040038E2 RID: 14562
		public float Max;
	}
}
