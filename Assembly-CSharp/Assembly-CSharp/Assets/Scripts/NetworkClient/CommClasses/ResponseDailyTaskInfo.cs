using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007BB RID: 1979
	internal class ResponseDailyTaskInfo : Response
	{
		// Token: 0x06003845 RID: 14405 RVA: 0x001851C4 File Offset: 0x001833C4
		public ResponseDailyTaskInfo(CharDailyTask daily)
		{
			this.type = 41;
			this.cmd = 1;
			this.charDaily = daily;
		}

		// Token: 0x0400368A RID: 13962
		public CharDailyTask charDaily;
	}
}
