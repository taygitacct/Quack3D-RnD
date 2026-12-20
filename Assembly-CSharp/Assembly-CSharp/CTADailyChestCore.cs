using System;
using UnityEngine;

// Token: 0x020000CD RID: 205
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Shop")]
public class CTADailyChestCore : ClientTriggerActionCore
{
	// Token: 0x06000386 RID: 902 RVA: 0x00013399 File Offset: 0x00011599
	protected override void OnExecute()
	{
		UIPreviewLoot.LoadShop(114);
	}
}
