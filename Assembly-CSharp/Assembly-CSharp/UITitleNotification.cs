using System;
using System.Collections.Generic;

// Token: 0x020006D8 RID: 1752
public class UITitleNotification : UINotificationIcon
{
	// Token: 0x0600330F RID: 13071 RVA: 0x00167F20 File Offset: 0x00166120
	public override bool ShouldIBeOn()
	{
		bool flag = false;
		foreach (KeyValuePair<int, Badge> keyValuePair in Badges.map)
		{
			if (keyValuePair.Value.isNew)
			{
				flag = true;
			}
		}
		if (this.notifIcon != null)
		{
			this.notifIcon.SetActive(flag);
		}
		return flag;
	}
}
