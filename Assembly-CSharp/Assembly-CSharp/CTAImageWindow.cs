using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000A6 RID: 166
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Image Window")]
public class CTAImageWindow : ClientTriggerAction
{
	// Token: 0x06000327 RID: 807 RVA: 0x000120E9 File Offset: 0x000102E9
	protected override void OnExecute()
	{
		UIImageWindow.LoadImageWindow(this.URL, this.Actions, this.Labels);
	}

	// Token: 0x04000281 RID: 641
	public string URL;

	// Token: 0x04000282 RID: 642
	public List<ClientTriggerAction> Actions;

	// Token: 0x04000283 RID: 643
	public List<string> Labels;
}
