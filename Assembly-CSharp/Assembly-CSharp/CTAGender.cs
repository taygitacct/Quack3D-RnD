using System;
using UnityEngine;

// Token: 0x020000A4 RID: 164
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Gender")]
public class CTAGender : ClientTriggerAction
{
	// Token: 0x06000323 RID: 803 RVA: 0x000120CA File Offset: 0x000102CA
	protected override void OnExecute()
	{
		UICharGender.Show();
	}
}
