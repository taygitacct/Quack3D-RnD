using System;
using UnityEngine;

// Token: 0x020000D3 RID: 211
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA IAP Store")]
public class CTAIAPStoreCore : ClientTriggerActionCore
{
	// Token: 0x06000392 RID: 914 RVA: 0x0001343B File Offset: 0x0001163B
	protected override void OnExecute()
	{
		UIIAPStore.Show(false);
	}
}
