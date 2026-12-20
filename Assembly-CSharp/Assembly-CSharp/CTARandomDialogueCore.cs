using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000DD RID: 221
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Random Dialogue")]
public class CTARandomDialogueCore : CTAAsyncCore
{
	// Token: 0x060003AB RID: 939 RVA: 0x00013782 File Offset: 0x00011982
	protected override void OnExecute()
	{
		DialogueSlotManager.Show(this.IDs[UnityEngine.Random.Range(0, this.IDs.Count)], new Action(base.OnComplete), this.SkipCompleteAction, 0);
	}

	// Token: 0x04000307 RID: 775
	public List<int> IDs = new List<int>();

	// Token: 0x04000308 RID: 776
	public bool SkipCompleteAction;
}
