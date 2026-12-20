using System;
using UnityEngine;

// Token: 0x020000A3 RID: 163
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Fancy Notify Player")]
public class CTAFancyNotifyPlayer : ClientTriggerAction
{
	// Token: 0x06000321 RID: 801 RVA: 0x000120AF File Offset: 0x000102AF
	protected override void OnExecute()
	{
		FancyNotification.ShowText(this.Title, this.Message);
	}

	// Token: 0x0400027F RID: 639
	public string Title;

	// Token: 0x04000280 RID: 640
	public string Message;
}
