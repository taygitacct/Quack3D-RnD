using System;
using UnityEngine;

// Token: 0x020000D1 RID: 209
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA External Link")]
public class CTAExternalLinkCore : ClientTriggerActionCore
{
	// Token: 0x0600038E RID: 910 RVA: 0x00013417 File Offset: 0x00011617
	protected override void OnExecute()
	{
		Confirmation.OpenUrl(this.Url);
	}

	// Token: 0x040002F5 RID: 757
	public string Url;
}
