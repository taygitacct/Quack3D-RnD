using System;
using UnityEngine;

// Token: 0x02000093 RID: 147
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Infusion")]
public class CTAAugmentReroll : ClientTriggerAction
{
	// Token: 0x060002FD RID: 765 RVA: 0x00011D57 File Offset: 0x0000FF57
	protected override void OnExecute()
	{
		UIAugmentReroll.Load();
	}

	// Token: 0x04000265 RID: 613
	public int ID;
}
