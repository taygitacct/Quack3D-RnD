using System;
using UnityEngine;

// Token: 0x020000A5 RID: 165
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA IAP Store")]
public class CTAIAPStore : ClientTriggerAction
{
	// Token: 0x06000325 RID: 805 RVA: 0x000120D9 File Offset: 0x000102D9
	protected override void OnExecute()
	{
		UIIAPStore.Show(false);
	}
}
