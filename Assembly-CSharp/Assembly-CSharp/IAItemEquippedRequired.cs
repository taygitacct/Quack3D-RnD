using System;
using UnityEngine;

// Token: 0x020000FF RID: 255
[AddComponentMenu("Interactivity/Requirements/IA Item Equipped Required")]
public class IAItemEquippedRequired : InteractionRequirement
{
	// Token: 0x06000439 RID: 1081 RVA: 0x000153E0 File Offset: 0x000135E0
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.IsItemEquipped(this.ItemID);
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x00015408 File Offset: 0x00013608
	public void OnEnable()
	{
		Session.MyPlayerData.ItemEquipped += this.OnEquipUpdate;
		Session.MyPlayerData.ItemUnequipped += this.OnEquipUpdate;
	}

	// Token: 0x0600043B RID: 1083 RVA: 0x00015436 File Offset: 0x00013636
	private void OnEquipUpdate(InventoryItem iItem)
	{
		if (iItem.ID == this.ItemID)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x0001544C File Offset: 0x0001364C
	public void OnDisable()
	{
		Session.MyPlayerData.ItemEquipped -= this.OnEquipUpdate;
		Session.MyPlayerData.ItemUnequipped -= this.OnEquipUpdate;
	}

	// Token: 0x0400034E RID: 846
	public int ItemID;

	// Token: 0x0400034F RID: 847
	public bool Not;
}
