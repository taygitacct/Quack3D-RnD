using System;
using System.Collections.Generic;

// Token: 0x02000345 RID: 837
public class Shop
{
	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06001C76 RID: 7286 RVA: 0x000B1A4C File Offset: 0x000AFC4C
	public bool IsUnboughtCollection
	{
		get
		{
			return this.CollectionBadgeID > 0 && !Session.MyPlayerData.HasBadgeID(this.CollectionBadgeID);
		}
	}

	// Token: 0x040015A1 RID: 5537
	public int ID;

	// Token: 0x040015A2 RID: 5538
	public ShopType Type;

	// Token: 0x040015A3 RID: 5539
	public string Name;

	// Token: 0x040015A4 RID: 5540
	public string BitFlagName;

	// Token: 0x040015A5 RID: 5541
	public byte BitFlagIndex;

	// Token: 0x040015A6 RID: 5542
	public int ScaleMapOverride;

	// Token: 0x040015A7 RID: 5543
	public bool IsCollectionPriceDC;

	// Token: 0x040015A8 RID: 5544
	public int CollectionPrice;

	// Token: 0x040015A9 RID: 5545
	public int CollectionBadgeID;

	// Token: 0x040015AA RID: 5546
	public DateTime? CollectionEndDate;

	// Token: 0x040015AB RID: 5547
	public List<ShopItem> Items;

	// Token: 0x040015AC RID: 5548
	public List<Item> CurrencyItems;
}
