using System;
using UnityEngine;

// Token: 0x020000DF RID: 223
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Shop")]
public class CTAShopCore : ClientTriggerActionCore
{
	// Token: 0x060003AF RID: 943 RVA: 0x000137EC File Offset: 0x000119EC
	protected override void OnExecute()
	{
		UIShop.LoadShop(this.ID, ShopType.Shop, 0);
	}

	// Token: 0x0400030B RID: 779
	public int ID;
}
