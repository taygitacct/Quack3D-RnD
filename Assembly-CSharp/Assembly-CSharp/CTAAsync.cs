using System;
using System.Collections.Generic;

// Token: 0x02000092 RID: 146
public class CTAAsync : ClientTriggerAction
{
	// Token: 0x060002FB RID: 763 RVA: 0x00011CE8 File Offset: 0x0000FEE8
	protected void OnComplete()
	{
		if (this.OnCompleteActions == null)
		{
			return;
		}
		foreach (ClientTriggerAction clientTriggerAction in this.OnCompleteActions)
		{
			clientTriggerAction.Execute();
		}
	}

	// Token: 0x04000264 RID: 612
	public List<ClientTriggerAction> OnCompleteActions = new List<ClientTriggerAction>();
}
