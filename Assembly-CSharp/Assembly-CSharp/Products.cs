using System;
using System.Collections.Generic;

// Token: 0x02000382 RID: 898
public static class Products
{
	// Token: 0x040017A8 RID: 6056
	public static Dictionary<ProductID, ProductDetail> ProductPackages = new Dictionary<ProductID, ProductDetail>
	{
		{
			ProductID.GUARDIAN,
			new ProductDetail(ProductID.GUARDIAN, "com.battleon.aq3d.guardian", 50001L, "Guardian Package", "ic9", 63, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.COLLECTORS_GUARDIAN,
			new ProductDetail(ProductID.COLLECTORS_GUARDIAN, "com.battleon.aq3d.collectorsdragon", 50002L, "Collector's Dragon Guardian", "iu0", 16, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.COLLECTOR_UPGRADE,
			new ProductDetail(ProductID.COLLECTOR_UPGRADE, "com.battleon.aq3d.collectorupg", 50003L, "Collector Dragon Upgrade", "iu0", 16, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.ADVENTURERS_PACK,
			new ProductDetail(ProductID.ADVENTURERS_PACK, "com.battleon.aq3d.starterpackdragon", 11002L, "Dragon Transformation Starter Pack", "ic10", 2, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.CRYSTALS_200,
			new ProductDetail(ProductID.CRYSTALS_200, "com.battleon.aq3d.crystals200", 20005L, "200 Dragon Crystals", "", 0, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.CRYSTALS_900,
			new ProductDetail(ProductID.CRYSTALS_900, "com.battleon.aq3d.crystals900", 20006L, "900 Dragon Crystals", "", 0, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.CRYSTALS_2000,
			new ProductDetail(ProductID.CRYSTALS_2000, "com.battleon.aq3d.crystals2000", 20007L, "2000 Dragon Crystals", "", 0, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.CRYSTALS_5000,
			new ProductDetail(ProductID.CRYSTALS_5000, "com.battleon.aq3d.crystals5000", 20008L, "5000 Dragon Crystals", "", 0, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.CRYSTALS_15000,
			new ProductDetail(ProductID.CRYSTALS_15000, "com.battleon.aq3d.crystals15000", 20009L, "15000 Dragon Crystals", "", 0, DateTime.MinValue, DateTime.MaxValue)
		},
		{
			ProductID.SPECIAL_EVENT_COLLECTION,
			new ProductDetail(ProductID.SPECIAL_EVENT_COLLECTION, "com.battleon.aq3d.specialeventcollection", 12001L, "Special Event Collection", "iu1", 23, new DateTime(2019, 11, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2020, 1, 1, 4, 0, 0, DateTimeKind.Utc))
		},
		{
			ProductID.VIP_SPECIAL_EVENT_COLLECTION,
			new ProductDetail(ProductID.VIP_SPECIAL_EVENT_COLLECTION, "com.battleon.aq3d.vipspecialeventcollection", 12002L, "VIP Special Event Collection", "iu1", 24, new DateTime(2019, 11, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2020, 1, 1, 4, 0, 0, DateTimeKind.Utc))
		},
		{
			ProductID.VIP_SPECIAL_EVENT_UPGRADE,
			new ProductDetail(ProductID.VIP_SPECIAL_EVENT_UPGRADE, "com.battleon.aq3d.vipspecialeventupgrade", 12003L, "VIP Special Event Upgrade", "iu1", 24, new DateTime(2019, 11, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2020, 1, 1, 4, 0, 0, DateTimeKind.Utc))
		},
		{
			ProductID.CRYSTALS_35000,
			new ProductDetail(ProductID.CRYSTALS_35000, "com.battleon.aq3d.crystals35000", 20010L, "35000 Dragon Crystals", "", 0, DateTime.MinValue, DateTime.MaxValue)
		}
	};
}
