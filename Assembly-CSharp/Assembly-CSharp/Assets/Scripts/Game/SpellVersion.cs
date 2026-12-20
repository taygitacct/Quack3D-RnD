using System;
using System.Collections.Generic;

namespace Assets.Scripts.Game
{
	// Token: 0x02000809 RID: 2057
	public class SpellVersion : IComparable<SpellVersion>
	{
		// Token: 0x060038E1 RID: 14561 RVA: 0x0018690F File Offset: 0x00184B0F
		private SpellVersion()
		{
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x00186924 File Offset: 0x00184B24
		public int CompareTo(SpellVersion other)
		{
			if (this.reqClass > other.reqClass)
			{
				return -1;
			}
			if (this.reqClass < other.reqClass)
			{
				return 1;
			}
			if (this.reqEffectIds.Count > other.reqEffectIds.Count)
			{
				return -1;
			}
			if (this.reqEffectIds.Count < other.reqEffectIds.Count)
			{
				return 1;
			}
			if (this.reqClassRank > other.reqClassRank)
			{
				return -1;
			}
			if (this.reqClassRank < other.reqClassRank)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0400377D RID: 14205
		public List<int> reqEffectIds = new List<int>();

		// Token: 0x0400377E RID: 14206
		public bool isSpellOverride;

		// Token: 0x0400377F RID: 14207
		public int reqClass;

		// Token: 0x04003780 RID: 14208
		public int reqClassRank;

		// Token: 0x04003781 RID: 14209
		public int combo;

		// Token: 0x04003782 RID: 14210
		public SpellTemplate spellTemplate;
	}
}
