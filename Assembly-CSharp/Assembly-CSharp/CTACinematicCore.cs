using System;
using UnityEngine;

// Token: 0x020000CA RID: 202
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Cinematic")]
public class CTACinematicCore : CTAAsyncCore
{
	// Token: 0x06000380 RID: 896 RVA: 0x00013354 File Offset: 0x00011554
	protected override void OnExecute()
	{
		DialogueSlotManager.Show(this.Name, new Action(base.OnComplete));
	}

	// Token: 0x040002ED RID: 749
	public string Name;
}
