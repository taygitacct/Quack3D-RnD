using System;
using UnityEngine;

// Token: 0x02000098 RID: 152
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Cinematic")]
public class CTACinematic : CTAAsync
{
	// Token: 0x06000307 RID: 775 RVA: 0x00011E7A File Offset: 0x0001007A
	protected override void OnExecute()
	{
		DialogueSlotManager.Show(this.Name, new Action(base.OnComplete));
	}

	// Token: 0x0400026B RID: 619
	public string Name;
}
