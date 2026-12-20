using System;

namespace Assets.Scripts.Game
{
	// Token: 0x02000802 RID: 2050
	public class EffectVersion : IComparable<EffectVersion>
	{
		// Token: 0x060038B9 RID: 14521 RVA: 0x00185F98 File Offset: 0x00184198
		private EffectVersion()
		{
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x00185FA0 File Offset: 0x001841A0
		public int CompareTo(EffectVersion other)
		{
			if (this.reqPassiveClassRank > other.reqPassiveClassRank)
			{
				return -1;
			}
			if (this.reqPassiveClassRank < other.reqPassiveClassRank)
			{
				return 1;
			}
			if (this.upgradeID > other.upgradeID)
			{
				return 1;
			}
			if (this.upgradeID < other.upgradeID)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x04003743 RID: 14147
		public int reqPassiveClassRank;

		// Token: 0x04003744 RID: 14148
		public int upgradeID;

		// Token: 0x04003745 RID: 14149
		public EffectTemplate effectTemplate;
	}
}
