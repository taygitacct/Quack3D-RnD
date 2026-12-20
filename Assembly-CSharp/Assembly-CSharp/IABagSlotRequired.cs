using System;
using UnityEngine;

// Token: 0x020000F6 RID: 246
[AddComponentMenu("Interactivity/Requirements/IA BagSlot Required")]
public class IABagSlotRequired : InteractionRequirement
{
	// Token: 0x0600040F RID: 1039 RVA: 0x00014EEC File Offset: 0x000130EC
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		int num = myPlayerData.BagSlots - myPlayerData.CountItemsInBank(0);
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

	// Token: 0x06000410 RID: 1040 RVA: 0x00014F64 File Offset: 0x00013164
	public void OnEnable()
	{
		Session.MyPlayerData.ItemAdded += this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved += this.OnItemAdded;
		Session.MyPlayerData.ItemUpdated += this.OnItemAdded;
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00014FB4 File Offset: 0x000131B4
	public void OnDisable()
	{
		Session.MyPlayerData.ItemAdded -= this.OnItemAdded;
		Session.MyPlayerData.ItemRemoved -= this.OnItemAdded;
		Session.MyPlayerData.ItemUpdated -= this.OnItemAdded;
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x00015003 File Offset: 0x00013203
	private void OnItemAdded(InventoryItem iItem)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0400033B RID: 827
	public int Quantity;

	// Token: 0x0400033C RID: 828
	public ComparisonType Comparison;
}
