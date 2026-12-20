using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000B5 RID: 181
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Random Dialogue")]
public class CTARandomDialogue : CTAAsync
{
	// Token: 0x0600034B RID: 843 RVA: 0x000127EE File Offset: 0x000109EE
	protected override void OnExecute()
	{
		DialogueSlotManager.Show(this.IDs[UnityEngine.Random.Range(0, this.IDs.Count)], new Action(base.OnComplete), this.SkipCompleteAction, 0);
	}

	// Token: 0x040002A0 RID: 672
	public List<int> IDs = new List<int>();

	// Token: 0x040002A1 RID: 673
	public bool SkipCompleteAction;
}
