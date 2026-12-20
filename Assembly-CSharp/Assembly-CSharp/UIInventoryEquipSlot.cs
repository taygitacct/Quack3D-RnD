using System;

// Token: 0x02000684 RID: 1668
public class UIInventoryEquipSlot : UIItem
{
	// Token: 0x06002DAA RID: 11690 RVA: 0x001228EC File Offset: 0x00120AEC
	public override void Init(Item item)
	{
		base.Init(item);
		if (item is InventoryItem)
		{
			InventoryItem inventoryItem = item as InventoryItem;
			this.ShowIcon(inventoryItem.EquipID);
		}
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x0012291C File Offset: 0x00120B1C
	private void ShowIcon(InventoryItem.Equip equipId)
	{
		if (this.IconEquipped != null)
		{
			this.IconEquipped.gameObject.SetActive(equipId == InventoryItem.Equip.Stat);
		}
		if (this.IconCostume != null)
		{
			this.IconCostume.gameObject.SetActive(equipId == InventoryItem.Equip.Cosmetic);
		}
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x0012296D File Offset: 0x00120B6D
	private void OnItemUpdate(InventoryItem item)
	{
		this.Init(item);
	}

	// Token: 0x04002B89 RID: 11145
	public UISprite IconEquipped;

	// Token: 0x04002B8A RID: 11146
	public UISprite IconCostume;
}
