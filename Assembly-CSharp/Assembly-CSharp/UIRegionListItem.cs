using System;
using UnityEngine;

// Token: 0x0200077D RID: 1917
public class UIRegionListItem : UIItem
{
	// Token: 0x06003778 RID: 14200 RVA: 0x001831E1 File Offset: 0x001813E1
	public void Load(RegionData rd)
	{
		this.region = rd;
		this.NameLabel.text = this.region.Name;
		this.icon_quest.SetActive(Session.MyPlayerData.HasQuestInRegion(this.region.ID));
	}

	// Token: 0x04003587 RID: 13703
	public RegionData region;

	// Token: 0x04003588 RID: 13704
	public GameObject icon_lock;

	// Token: 0x04003589 RID: 13705
	public GameObject icon_quest;

	// Token: 0x0400358A RID: 13706
	public MapRegionsBtn mapRegionsBtn;

	// Token: 0x0400358B RID: 13707
	public MapNode mapNode;
}
