using System;
using UnityEngine;

// Token: 0x020000AA RID: 170
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Load Class UI")]
public class CTALoadClassUI : ClientTriggerAction
{
	// Token: 0x0600032F RID: 815 RVA: 0x00012141 File Offset: 0x00010341
	protected override void OnExecute()
	{
		UICharClasses.LoadByID(this.ClassID);
	}

	// Token: 0x04000286 RID: 646
	public int ClassID;
}
