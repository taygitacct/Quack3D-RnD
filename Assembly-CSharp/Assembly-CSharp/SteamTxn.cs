using System;

// Token: 0x0200038D RID: 909
public class SteamTxn : InitTxnResponse, ITransaction
{
	// Token: 0x06001E7D RID: 7805 RVA: 0x000BCBB1 File Offset: 0x000BADB1
	public SteamTxn(InitTxnResponse rsp)
	{
		base.AddResponse(rsp.response);
	}

	// Token: 0x06001E7E RID: 7806 RVA: 0x000BCBC5 File Offset: 0x000BADC5
	public string GetProductID()
	{
		return this.response.result;
	}

	// Token: 0x06001E7F RID: 7807 RVA: 0x000BCBD2 File Offset: 0x000BADD2
	public string GetReceipt()
	{
		return this.response.@params.orderid.ToString();
	}

	// Token: 0x06001E80 RID: 7808 RVA: 0x000BCBE9 File Offset: 0x000BADE9
	public string GetTransactionID()
	{
		return this.response.@params.transid.ToString();
	}
}
