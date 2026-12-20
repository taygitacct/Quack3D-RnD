using System;
using UnityEngine;

// Token: 0x020000CB RID: 203
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Craft Shop")]
public class CTACraftShopCore : ClientTriggerActionCore
{
	// Token: 0x06000382 RID: 898 RVA: 0x00013375 File Offset: 0x00011575
	protected override void OnExecute()
	{
		UIMerge.Load(this.ID);
	}

	// Token: 0x040002EE RID: 750
	public int ID;
}
