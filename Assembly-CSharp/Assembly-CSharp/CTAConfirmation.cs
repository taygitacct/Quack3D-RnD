using System;
using UnityEngine;

// Token: 0x0200009B RID: 155
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Confirmation")]
public class CTAConfirmation : ClientTriggerAction
{
	// Token: 0x0600030D RID: 781 RVA: 0x00011ECA File Offset: 0x000100CA
	protected override void OnExecute()
	{
		Confirmation.Show(this.Title, this.Message, this.YesLabel, this.NoLabel, new Action<bool>(this.Callback), this.Closable, this.EnableCollider, false);
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00011F02 File Offset: 0x00010102
	private void Callback(bool yes)
	{
		if (yes)
		{
			if (this.YesAction != null)
			{
				this.YesAction.Execute();
				return;
			}
		}
		else if (this.NoAction != null)
		{
			this.NoAction.Execute();
		}
	}

	// Token: 0x0400026E RID: 622
	public string Title;

	// Token: 0x0400026F RID: 623
	public string Message;

	// Token: 0x04000270 RID: 624
	public string YesLabel = "Yes";

	// Token: 0x04000271 RID: 625
	public string NoLabel = "No";

	// Token: 0x04000272 RID: 626
	public bool Closable;

	// Token: 0x04000273 RID: 627
	public bool EnableCollider;

	// Token: 0x04000274 RID: 628
	public ClientTriggerAction YesAction;

	// Token: 0x04000275 RID: 629
	public ClientTriggerAction NoAction;
}
