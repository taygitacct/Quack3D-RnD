using System;
using System.Collections.Generic;

// Token: 0x0200068A RID: 1674
public class UIInventoryNotification : UINotificationIcon
{
	// Token: 0x06002DDE RID: 11742 RVA: 0x00124190 File Offset: 0x00122390
	public override bool ShouldIBeOn()
	{
		bool flag = false;
		using (List<InventoryItem>.Enumerator enumerator = Session.MyPlayerData.items.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsNew)
				{
					flag = true;
				}
			}
		}
		if (this.notifIcon != null)
		{
			this.notifIcon.SetActive(flag);
		}
		return flag;
	}
}
