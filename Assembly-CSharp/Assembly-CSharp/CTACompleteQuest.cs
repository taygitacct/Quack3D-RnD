using System;
using UnityEngine;

// Token: 0x0200009A RID: 154
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Complete Quest")]
public class CTACompleteQuest : ClientTriggerAction
{
	// Token: 0x0600030B RID: 779 RVA: 0x00011EB0 File Offset: 0x000100B0
	protected override void OnExecute()
	{
		Game.Instance.SendQuestCompleteRequest(this.ID);
	}

	// Token: 0x0400026D RID: 621
	public int ID;
}
