using System;
using UnityEngine;

// Token: 0x020000CC RID: 204
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Customize")]
public class CTACustomizeCore : ClientTriggerActionCore
{
	// Token: 0x06000384 RID: 900 RVA: 0x0001338A File Offset: 0x0001158A
	protected override void OnExecute()
	{
		UICharCustomize.Show();
	}
}
