using System;

// Token: 0x02000388 RID: 904
[Serializable]
public class InitTxnResponse
{
	// Token: 0x06001E76 RID: 7798 RVA: 0x000BCB61 File Offset: 0x000BAD61
	protected void AddResponse(InitTxnR rsp)
	{
		this.response = rsp;
	}

	// Token: 0x040017C1 RID: 6081
	public InitTxnR response;
}
