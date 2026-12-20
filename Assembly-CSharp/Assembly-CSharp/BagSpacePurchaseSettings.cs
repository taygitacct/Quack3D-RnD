using System;

// Token: 0x0200061A RID: 1562
public class BagSpacePurchaseSettings
{
	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x060027C2 RID: 10178 RVA: 0x000EA512 File Offset: 0x000E8712
	public Badge BundleBadge
	{
		get
		{
			return Badges.Get(this.FirstTimePurchaseBadgeID);
		}
	}

	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x060027C3 RID: 10179 RVA: 0x000EA51F File Offset: 0x000E871F
	public bool HasPurchasedBundle
	{
		get
		{
			return Session.MyPlayerData.HasBadgeID(this.FirstTimePurchaseBadgeID);
		}
	}

	// Token: 0x040025A7 RID: 9639
	public int AdditionalBagSlotLimit;

	// Token: 0x040025A8 RID: 9640
	public int SlotsPerBundlePurchase;

	// Token: 0x040025A9 RID: 9641
	public int BundleCost;

	// Token: 0x040025AA RID: 9642
	public int FirstTimeBundleCost;

	// Token: 0x040025AB RID: 9643
	public int SlotsPerIndividualPurchase;

	// Token: 0x040025AC RID: 9644
	public int IndividualCost;

	// Token: 0x040025AD RID: 9645
	public int FirstTimePurchaseBadgeID;
}
