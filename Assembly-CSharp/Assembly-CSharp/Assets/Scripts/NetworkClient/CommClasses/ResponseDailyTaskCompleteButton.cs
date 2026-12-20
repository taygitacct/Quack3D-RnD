using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D9 RID: 2009
	internal class ResponseDailyTaskCompleteButton : Request
	{
		// Token: 0x06003873 RID: 14451 RVA: 0x001856A1 File Offset: 0x001838A1
		public ResponseDailyTaskCompleteButton(int id)
		{
			this.type = 41;
			this.cmd = 1;
			this.taskID = id;
		}

		// Token: 0x040036D9 RID: 14041
		public int taskID;
	}
}
