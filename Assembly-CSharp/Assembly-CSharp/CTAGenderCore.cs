using System;
using UnityEngine;

// Token: 0x020000D2 RID: 210
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Gender")]
public class CTAGenderCore : ClientTriggerActionCore
{
	// Token: 0x06000390 RID: 912 RVA: 0x0001342C File Offset: 0x0001162C
	protected override void OnExecute()
	{
		UICharGender.Show();
	}
}
