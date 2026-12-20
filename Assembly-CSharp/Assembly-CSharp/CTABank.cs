using System;
using UnityEngine;

// Token: 0x02000094 RID: 148
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Bank")]
public class CTABank : ClientTriggerAction
{
	// Token: 0x060002FF RID: 767 RVA: 0x00011D66 File Offset: 0x0000FF66
	protected override void OnExecute()
	{
		UIBankManager.Show();
	}
}
