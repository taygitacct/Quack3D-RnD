using System;
using UnityEngine;

// Token: 0x0200009D RID: 157
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Customize")]
public class CTACustomize : ClientTriggerAction
{
	// Token: 0x06000312 RID: 786 RVA: 0x00011F6D File Offset: 0x0001016D
	protected override void OnExecute()
	{
		UICharCustomize.Show();
	}
}
