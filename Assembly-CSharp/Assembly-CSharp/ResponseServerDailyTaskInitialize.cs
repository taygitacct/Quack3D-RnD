using System;
using System.Collections.Generic;

// Token: 0x0200025A RID: 602
internal class ResponseServerDailyTaskInitialize : Response
{
	// Token: 0x0600100B RID: 4107 RVA: 0x0005DD08 File Offset: 0x0005BF08
	public ResponseServerDailyTaskInitialize(List<DailyTask> tasks, List<CharDailyTask> charTasks)
	{
		this.type = 42;
		this.cmd = 1;
		this.dailyTasks = tasks;
		this.charDailyTasks = charTasks;
	}

	// Token: 0x04000BD9 RID: 3033
	public List<DailyTask> dailyTasks;

	// Token: 0x04000BDA RID: 3034
	public List<CharDailyTask> charDailyTasks;
}
