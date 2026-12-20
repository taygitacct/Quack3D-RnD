using System;
using UnityEngine;

// Token: 0x020000A7 RID: 167
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Image Window Close")]
public class CTAImageWindowClose : ClientTriggerAction
{
	// Token: 0x06000329 RID: 809 RVA: 0x0001210A File Offset: 0x0001030A
	protected override void OnExecute()
	{
		UIImageWindow.CloseWindow();
	}
}
