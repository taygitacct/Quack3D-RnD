using System;
using UnityEngine;

// Token: 0x0200009C RID: 156
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Craft Shop")]
public class CTACraftShop : ClientTriggerAction
{
	// Token: 0x06000310 RID: 784 RVA: 0x00011F58 File Offset: 0x00010158
	protected override void OnExecute()
	{
		UIMerge.Load(this.ID);
	}

	// Token: 0x04000276 RID: 630
	public int ID;
}
