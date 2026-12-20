using System;
using UnityEngine;

// Token: 0x0200009F RID: 159
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Dialogue")]
public class CTADialogue : CTAAsync
{
	// Token: 0x06000316 RID: 790 RVA: 0x00011F8D File Offset: 0x0001018D
	protected override void OnExecute()
	{
		DialogueSlotManager.Show(this.ID, new Action(base.OnComplete), this.SkipCompleteAction, 0);
	}

	// Token: 0x04000277 RID: 631
	public int ID;

	// Token: 0x04000278 RID: 632
	public bool SkipCompleteAction;
}
