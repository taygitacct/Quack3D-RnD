using System;
using UnityEngine;

// Token: 0x020000D9 RID: 217
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Open Apop")]
public class CTAOpenApopCore : ClientTriggerActionCore
{
	// Token: 0x060003A2 RID: 930 RVA: 0x0001365C File Offset: 0x0001185C
	protected override void OnExecute()
	{
		ApopViewer.Show(this.ApopID);
	}

	// Token: 0x04000302 RID: 770
	public int ApopID;
}
