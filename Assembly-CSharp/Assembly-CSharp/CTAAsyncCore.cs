using System;
using System.Collections.Generic;

// Token: 0x020000C6 RID: 198
public class CTAAsyncCore : ClientTriggerActionCore
{
	// Token: 0x06000378 RID: 888 RVA: 0x000132A8 File Offset: 0x000114A8
	protected void OnComplete()
	{
		if (this.OnCompleteActions == null)
		{
			return;
		}
		foreach (ClientTriggerActionCore clientTriggerActionCore in this.OnCompleteActions)
		{
			clientTriggerActionCore.Execute();
		}
	}

	// Token: 0x040002EA RID: 746
	public List<ClientTriggerActionCore> OnCompleteActions = new List<ClientTriggerActionCore>();
}
