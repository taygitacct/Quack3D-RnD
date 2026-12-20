using System;
using UnityEngine;

// Token: 0x0200075C RID: 1884
public class UIMapListItem : UIItem
{
	// Token: 0x0600369B RID: 13979 RVA: 0x0017F170 File Offset: 0x0017D370
	public void Load(AreaData ad)
	{
		this.area = ad;
		this.NameLabel.text = this.area.displayName;
		this.icon_quest.SetActive(Session.MyPlayerData.CurrentlyTrackedQuest != null && Session.MyPlayerData.CurrentlyTrackedQuest.TargetMapId == ad.id);
		this.icon_lock.SetActive(!this.IsAvailable());
	}

	// Token: 0x0600369C RID: 13980 RVA: 0x0017F1DF File Offset: 0x0017D3DF
	public bool IsAvailable()
	{
		return Session.MyPlayerData.CheckBitFlag(this.area.UnlockBitFlagName, (byte)this.area.UnlockBitFlagIndex);
	}

	// Token: 0x04003484 RID: 13444
	public AreaData area;

	// Token: 0x04003485 RID: 13445
	public GameObject icon_lock;

	// Token: 0x04003486 RID: 13446
	public GameObject icon_quest;
}
