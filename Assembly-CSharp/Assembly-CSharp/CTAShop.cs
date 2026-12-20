using System;
using UnityEngine;

// Token: 0x020000BB RID: 187
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Shop")]
public class CTAShop : ClientTriggerAction
{
	// Token: 0x0600035B RID: 859 RVA: 0x000129C9 File Offset: 0x00010BC9
	protected override void OnExecute()
	{
		UIShop.LoadShop(this.ID, ShopType.Shop, 0);
	}

	// Token: 0x040002BD RID: 701
	public int ID;
}
