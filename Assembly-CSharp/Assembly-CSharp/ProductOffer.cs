using System;

// Token: 0x02000380 RID: 896
public class ProductOffer
{
	// Token: 0x06001E6C RID: 7788 RVA: 0x000BC837 File Offset: 0x000BAA37
	public ProductOffer()
	{
	}

	// Token: 0x06001E6D RID: 7789 RVA: 0x000BC83F File Offset: 0x000BAA3F
	public ProductOffer(ProductID productID, DateTime expireUTC)
	{
		this.ProductID = productID;
		this.ExpireUTC = expireUTC;
	}

	// Token: 0x04001798 RID: 6040
	public ProductID ProductID;

	// Token: 0x04001799 RID: 6041
	public DateTime ExpireUTC;
}
