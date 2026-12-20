using System;
using UnityEngine;

// Token: 0x020000D4 RID: 212
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Infusion")]
public class CTAInfusionCore : ClientTriggerActionCore
{
	// Token: 0x06000394 RID: 916 RVA: 0x0001344B File Offset: 0x0001164B
	protected override void OnExecute()
	{
		UIInfusion.Load();
	}

	// Token: 0x040002F6 RID: 758
	public int ID;
}
