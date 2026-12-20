using System;
using UnityEngine;

// Token: 0x0200009E RID: 158
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Shop")]
public class CTADailyChest : ClientTriggerAction
{
	// Token: 0x06000314 RID: 788 RVA: 0x00011F7C File Offset: 0x0001017C
	protected override void OnExecute()
	{
		UIPreviewLoot.LoadShop(114);
	}
}
