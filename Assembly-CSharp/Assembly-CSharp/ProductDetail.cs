using System;

// Token: 0x0200037F RID: 895
public class ProductDetail
{
	// Token: 0x06001E68 RID: 7784 RVA: 0x000BC778 File Offset: 0x000BA978
	public ProductDetail(ProductID id, string storeProductID, long steamID, string title, string bitFlagName, int bitFlagIndex, DateTime start, DateTime end)
	{
		this.ID = id;
		this.StoreProductID = storeProductID;
		this.Title = title;
		this.BitFlagName = bitFlagName;
		this.BitFlagIndex = bitFlagIndex;
		this.startDate = start;
		this.endDate = end;
		this.SteamProductID = steamID;
	}

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06001E69 RID: 7785 RVA: 0x000BC7C8 File Offset: 0x000BA9C8
	public bool HasBadge
	{
		get
		{
			return !string.IsNullOrEmpty(this.BitFlagName) && this.BitFlagIndex > 0;
		}
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06001E6A RID: 7786 RVA: 0x000BC7E2 File Offset: 0x000BA9E2
	public bool IsDCPackage
	{
		get
		{
			return this.ID == ProductID.CRYSTALS_200 || this.ID == ProductID.CRYSTALS_900 || this.ID == ProductID.CRYSTALS_2000 || this.ID == ProductID.CRYSTALS_5000 || this.ID == ProductID.CRYSTALS_15000 || this.ID == ProductID.CRYSTALS_35000;
		}
	}

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x06001E6B RID: 7787 RVA: 0x000BC822 File Offset: 0x000BAA22
	public string Type
	{
		get
		{
			if (!this.IsDCPackage)
			{
				return "Package";
			}
			return "DC";
		}
	}

	// Token: 0x0400178F RID: 6031
	public ProductID ID;

	// Token: 0x04001790 RID: 6032
	public string StoreProductID;

	// Token: 0x04001791 RID: 6033
	public long SteamProductID;

	// Token: 0x04001792 RID: 6034
	public decimal DollarPrice;

	// Token: 0x04001793 RID: 6035
	public string Title;

	// Token: 0x04001794 RID: 6036
	public string BitFlagName;

	// Token: 0x04001795 RID: 6037
	public int BitFlagIndex;

	// Token: 0x04001796 RID: 6038
	public DateTime startDate;

	// Token: 0x04001797 RID: 6039
	public DateTime endDate;
}
