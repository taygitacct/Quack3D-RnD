using System;
using UnityEngine;

// Token: 0x0200065D RID: 1629
public class UICraftingNotification : UINotificationIcon
{
	// Token: 0x06002A6C RID: 10860 RVA: 0x000F9160 File Offset: 0x000F7360
	public override bool ShouldIBeOn()
	{
		int num = 0;
		bool flag = false;
		for (int i = 0; i < Session.MyPlayerData.merges.Count; i++)
		{
			if (Session.MyPlayerData.merges[i].MergeMinutes <= 0f || (Session.MyPlayerData.merges[i].TSComplete.Value - GameTime.ServerTime).TotalSeconds <= 0.0)
			{
				num++;
			}
		}
		if (num > PlayerPrefs.GetInt("recordedMergeTotal"))
		{
			flag = true;
		}
		if (this.notifIcon != null)
		{
			this.notifIcon.SetActive(flag);
		}
		return flag;
	}
}
