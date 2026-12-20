using System;

// Token: 0x02000075 RID: 117
public class IAItemRequiredCore : IARequiredCore
{
	// Token: 0x060002A6 RID: 678 RVA: 0x00010C4C File Offset: 0x0000EE4C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		int num = 0;
		foreach (InventoryItem inventoryItem in Session.MyPlayerData.items)
		{
			if (inventoryItem.ID == this.ItemID)
			{
				num += inventoryItem.Qty;
			}
		}
		switch (this.Comparison)
		{
		case ComparisonType.GreaterThanOrEqual:
			return num >= this.Quantity;
		case ComparisonType.GreaterThan:
			return num > this.Quantity;
		case ComparisonType.Equal:
			return num == this.Quantity;
		case ComparisonType.LessThan:
			return num < this.Quantity;
		case ComparisonType.LessThanOrEqual:
			return num <= this.Quantity;
		default:
			return false;
		}
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00010D14 File Offset: 0x0000EF14
	public IAItemRequiredCore()
	{
		Session.MyPlayerData.ItemAdded += this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved += this.OnItemAdded;
		Session.MyPlayerData.ItemUpdated += this.OnItemAdded;
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00010D69 File Offset: 0x0000EF69
	private void OnItemAdded(InventoryItem iItem)
	{
		if (iItem.ID == this.ItemID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00010D80 File Offset: 0x0000EF80
	~IAItemRequiredCore()
	{
		Session.MyPlayerData.ItemAdded -= this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved -= this.OnItemAdded;
		Session.MyPlayerData.ItemUpdated -= this.OnItemAdded;
	}

	// Token: 0x0400021A RID: 538
	public int ItemID;

	// Token: 0x0400021B RID: 539
	public int Quantity;

	// Token: 0x0400021C RID: 540
	public ComparisonType Comparison;
}
