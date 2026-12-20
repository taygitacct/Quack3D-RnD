using System;

// Token: 0x02000545 RID: 1349
public class ResponseProductOfferSet : Response
{
	// Token: 0x0600220E RID: 8718 RVA: 0x000CBBF2 File Offset: 0x000C9DF2
	public ResponseProductOfferSet()
	{
		this.type = 36;
		this.cmd = 1;
	}

	// Token: 0x0600220F RID: 8719 RVA: 0x000CBC09 File Offset: 0x000C9E09
	public ResponseProductOfferSet(ProductID productID, DateTime expireUTC)
	{
		this.type = 36;
		this.cmd = 1;
		this.ProductID = productID;
		this.ExpireUTC = expireUTC;
	}

	// Token: 0x04001F21 RID: 7969
	public ProductID ProductID;

	// Token: 0x04001F22 RID: 7970
	public DateTime ExpireUTC;
}
