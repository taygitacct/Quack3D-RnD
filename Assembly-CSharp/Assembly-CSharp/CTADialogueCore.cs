using System;
using UnityEngine;

// Token: 0x020000CE RID: 206
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Dialogue")]
public class CTADialogueCore : CTAAsyncCore
{
	// Token: 0x06000388 RID: 904 RVA: 0x000133AA File Offset: 0x000115AA
	protected override void OnExecute()
	{
		DialogueSlotManager.Show(this.ID, new Action(base.OnComplete), this.SkipCompleteAction, 0);
	}

	// Token: 0x040002EF RID: 751
	public int ID;

	// Token: 0x040002F0 RID: 752
	public bool SkipCompleteAction;
}
