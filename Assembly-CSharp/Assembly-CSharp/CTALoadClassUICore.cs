using System;
using UnityEngine;

// Token: 0x020000D7 RID: 215
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Load Class UI")]
public class CTALoadClassUICore : ClientTriggerActionCore
{
	// Token: 0x0600039A RID: 922 RVA: 0x00013488 File Offset: 0x00011688
	protected override void OnExecute()
	{
		UICharClasses.LoadByID(this.ClassID);
	}

	// Token: 0x040002F9 RID: 761
	public int ClassID;
}
