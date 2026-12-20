using System;
using UnityEngine;

// Token: 0x02000100 RID: 256
[AddComponentMenu("Interactivity/Requirements/IA Item Required")]
public class IAItemRequired : InteractionRequirement
{
	// Token: 0x0600043E RID: 1086 RVA: 0x00015484 File Offset: 0x00013684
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

	// Token: 0x0600043F RID: 1087 RVA: 0x0001554C File Offset: 0x0001374C
	public void OnEnable()
	{
		Session.MyPlayerData.ItemAdded += this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved += this.OnItemAdded;
		Session.MyPlayerData.ItemUpdated += this.OnItemAdded;
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x0001559B File Offset: 0x0001379B
	private void OnItemAdded(InventoryItem iItem)
	{
		if (iItem.ID == this.ItemID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x000155B4 File Offset: 0x000137B4
	public void OnDisable()
	{
		Session.MyPlayerData.ItemAdded -= this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved -= this.OnItemAdded;
		Session.MyPlayerData.ItemUpdated -= this.OnItemAdded;
	}

	// Token: 0x04000350 RID: 848
	public int ItemID;

	// Token: 0x04000351 RID: 849
	public int Quantity;

	// Token: 0x04000352 RID: 850
	public ComparisonType Comparison;
}
