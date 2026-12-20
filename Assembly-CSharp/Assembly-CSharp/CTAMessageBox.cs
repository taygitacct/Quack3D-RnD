using System;
using UnityEngine;

// Token: 0x020000AB RID: 171
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Message Box")]
public class CTAMessageBox : ClientTriggerAction
{
	// Token: 0x06000331 RID: 817 RVA: 0x00012156 File Offset: 0x00010356
	protected override void OnExecute()
	{
		MessageBox.Show(this.Title, this.Message, this.OKLabel, new Action(this.Callback));
	}

	// Token: 0x06000332 RID: 818 RVA: 0x0001217B File Offset: 0x0001037B
	private void Callback()
	{
		if (this.Action != null)
		{
			this.Action.Execute();
		}
	}

	// Token: 0x04000287 RID: 647
	public string Title;

	// Token: 0x04000288 RID: 648
	public string Message;

	// Token: 0x04000289 RID: 649
	public string OKLabel = "OK";

	// Token: 0x0400028A RID: 650
	public ClientTriggerAction Action;
}
