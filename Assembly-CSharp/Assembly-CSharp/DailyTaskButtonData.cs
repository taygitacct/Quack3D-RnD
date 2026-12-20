using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class DailyTaskButtonData : MonoBehaviour
{
	// Token: 0x0600017F RID: 383 RVA: 0x0000C228 File Offset: 0x0000A428
	public void sendCompletionRequest()
	{
		base.GetComponent<UIButton>().isEnabled = false;
		Session.MyPlayerData.charDailyTasks[this.task.taskID - 1].collected = true;
		Game.Instance.SendDailyTaskUpdateRequest(this.task.taskID);
		Session.MyPlayerData.UpdateDailyTaskInfo(Session.MyPlayerData.charDailyTasks[this.task.taskID - 1]);
	}

	// Token: 0x0400013D RID: 317
	public CombinedDailyTask task;
}
