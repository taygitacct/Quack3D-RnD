using System;
using UnityEngine;

// Token: 0x020000C8 RID: 200
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Bank")]
public class CTABankCore : ClientTriggerActionCore
{
	// Token: 0x0600037C RID: 892 RVA: 0x00013326 File Offset: 0x00011526
	protected override void OnExecute()
	{
		UIBankManager.Show();
	}
}
