using System;
using UnityEngine;

// Token: 0x020000A2 RID: 162
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA External Link")]
public class CTAExternalLink : ClientTriggerAction
{
	// Token: 0x0600031F RID: 799 RVA: 0x0001209A File Offset: 0x0001029A
	protected override void OnExecute()
	{
		Confirmation.OpenUrl(this.Url);
	}

	// Token: 0x0400027E RID: 638
	public string Url;
}
