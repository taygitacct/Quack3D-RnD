using System;

// Token: 0x02000383 RID: 899
[Serializable]
public class FinalizeTxn
{
	// Token: 0x06001E6F RID: 7791 RVA: 0x000BCB1D File Offset: 0x000BAD1D
	public FinalizeTxn(long _orderid, int _appid)
	{
		this.orderid = _orderid;
		this.appid = _appid;
	}

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x06001E70 RID: 7792 RVA: 0x000BCB33 File Offset: 0x000BAD33
	public string Postdata
	{
		get
		{
			return "";
		}
	}

	// Token: 0x040017A9 RID: 6057
	public long orderid;

	// Token: 0x040017AA RID: 6058
	public int appid;
}
