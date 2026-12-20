using System;
using UnityEngine;

// Token: 0x020000C7 RID: 199
[AddComponentMenu("Interactivity/Client Trigger Actions/Core/CTA AugmentReroll Core")]
public class CTAAugmentRerollCore : ClientTriggerActionCore
{
	// Token: 0x0600037A RID: 890 RVA: 0x00013317 File Offset: 0x00011517
	protected override void OnExecute()
	{
		UIAugmentReroll.Load();
	}

	// Token: 0x040002EB RID: 747
	public int ID;
}
