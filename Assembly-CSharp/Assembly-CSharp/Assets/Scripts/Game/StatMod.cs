using System;
using StatCurves;

namespace Assets.Scripts.Game
{
	// Token: 0x0200080A RID: 2058
	public class StatMod
	{
		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060038E3 RID: 14563 RVA: 0x001869A6 File Offset: 0x00184BA6
		public bool IsDynamic
		{
			get
			{
				return this.useInverseHealth;
			}
		}

		// Token: 0x04003783 RID: 14211
		public Stat stat;

		// Token: 0x04003784 RID: 14212
		public StatMod.ModType type;

		// Token: 0x04003785 RID: 14213
		public bool useInverseHealth;

		// Token: 0x04003786 RID: 14214
		public float percent;

		// Token: 0x04003787 RID: 14215
		public float flat;

		// Token: 0x04003788 RID: 14216
		public bool hideDesc;

		// Token: 0x02000E41 RID: 3649
		public enum ModType
		{
			// Token: 0x040053F6 RID: 21494
			Base,
			// Token: 0x040053F7 RID: 21495
			Current,
			// Token: 0x040053F8 RID: 21496
			Expected
		}
	}
}
