using System;
using UnityEngine;

// Token: 0x020000C9 RID: 201
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Chat Command")]
public class CTAChatCommandCore : ClientTriggerActionCore
{
	// Token: 0x0600037E RID: 894 RVA: 0x00013335 File Offset: 0x00011535
	protected override void OnExecute()
	{
		ChatCommands.RunCommand("/" + this.CommandText);
	}

	// Token: 0x040002EC RID: 748
	public string CommandText;
}
