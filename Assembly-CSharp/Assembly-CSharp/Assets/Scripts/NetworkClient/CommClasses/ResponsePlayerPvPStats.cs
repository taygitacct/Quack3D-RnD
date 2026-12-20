using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007F2 RID: 2034
	public class ResponsePlayerPvPStats : Response
	{
		// Token: 0x06003897 RID: 14487 RVA: 0x00185861 File Offset: 0x00183A61
		public ResponsePlayerPvPStats()
		{
			this.type = 36;
			this.cmd = 7;
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x00185878 File Offset: 0x00183A78
		public ResponsePlayerPvPStats(PvpPlayerStats pvpStats)
		{
			this.type = 36;
			this.cmd = 7;
			this.pvpStats = pvpStats;
		}

		// Token: 0x04003712 RID: 14098
		public PvpPlayerStats pvpStats;
	}
}
