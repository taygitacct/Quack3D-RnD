using System;
using UnityEngine;

// Token: 0x02000745 RID: 1861
public class UIDailyRewardItem : UIItem
{
	// Token: 0x0600357F RID: 13695 RVA: 0x00176B47 File Offset: 0x00174D47
	public void Init(Item item, int day)
	{
		base.Init(item);
		this.Day = day;
		this.InfoLabel.text = this.GetRewardText(item);
	}

	// Token: 0x06003580 RID: 13696 RVA: 0x00176B69 File Offset: 0x00174D69
	private string GetRewardText(Item item)
	{
		return "[5e5e5e]Day " + this.Day.ToString() + "[-]";
	}

	// Token: 0x04003350 RID: 13136
	[HideInInspector]
	public int Day;
}
