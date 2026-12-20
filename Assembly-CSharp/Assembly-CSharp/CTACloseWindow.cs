using System;
using UnityEngine;

// Token: 0x02000099 RID: 153
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Close Window")]
public class CTACloseWindow : ClientTriggerAction
{
	// Token: 0x06000309 RID: 777 RVA: 0x00011E9B File Offset: 0x0001009B
	protected override void OnExecute()
	{
		this.window.Close();
	}

	// Token: 0x0400026C RID: 620
	public UIWindow window;
}
