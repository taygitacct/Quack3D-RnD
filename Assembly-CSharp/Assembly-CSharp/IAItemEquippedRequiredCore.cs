using System;

// Token: 0x02000074 RID: 116
public class IAItemEquippedRequiredCore : IARequiredCore
{
	// Token: 0x060002A2 RID: 674 RVA: 0x00010B84 File Offset: 0x0000ED84
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.IsItemEquipped(this.ItemID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00010BAC File Offset: 0x0000EDAC
	public IAItemEquippedRequiredCore()
	{
		Session.MyPlayerData.ItemEquipped += this.OnEquipUpdate;
		Session.MyPlayerData.ItemUnequipped += this.OnEquipUpdate;
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00010BE0 File Offset: 0x0000EDE0
	private void OnEquipUpdate(InventoryItem iItem)
	{
		if (iItem.ID == this.ItemID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00010BF8 File Offset: 0x0000EDF8
	~IAItemEquippedRequiredCore()
	{
		Session.MyPlayerData.ItemEquipped -= this.OnEquipUpdate;
		Session.MyPlayerData.ItemUnequipped -= this.OnEquipUpdate;
	}

	// Token: 0x04000218 RID: 536
	public int ItemID;

	// Token: 0x04000219 RID: 537
	public bool Not;
}
