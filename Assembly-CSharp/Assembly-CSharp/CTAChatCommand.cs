using System;
using UnityEngine;

// Token: 0x02000097 RID: 151
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Chat Command")]
public class CTAChatCommand : ClientTriggerAction
{
	// Token: 0x06000305 RID: 773 RVA: 0x00011E34 File Offset: 0x00010034
	protected override void OnExecute()
	{
		foreach (string str in this.CommandText.Split('|', StringSplitOptions.None))
		{
			ChatCommands.RunCommand("/" + str);
		}
	}

	// Token: 0x0400026A RID: 618
	public string CommandText;
}
