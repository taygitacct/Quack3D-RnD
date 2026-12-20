using System;

// Token: 0x02000375 RID: 885
public class HouseItemInfo
{
	// Token: 0x06001DB6 RID: 7606 RVA: 0x000B9900 File Offset: 0x000B7B00
	public HouseItemInfo()
	{
	}

	// Token: 0x06001DB7 RID: 7607 RVA: 0x000B9908 File Offset: 0x000B7B08
	public HouseItemInfo(InventoryItem iItem)
	{
		this.bInfo = iItem.bundle;
		this.AssetName = iItem.AssetName;
		this.ItemID = iItem.ID;
		this.ColorR = iItem.ColorR;
		this.ColorG = iItem.ColorG;
		this.ColorB = iItem.ColorB;
		this.BlendModeR = iItem.BlendModeR;
		this.BlendModeG = iItem.BlendModeG;
		this.BlendModeB = iItem.BlendModeB;
		this.IsRaw = iItem.IsRaw;
	}

	// Token: 0x06001DB8 RID: 7608 RVA: 0x000B9994 File Offset: 0x000B7B94
	public EquipItem ToTintItem(int itemID)
	{
		return new EquipItem
		{
			ID = itemID,
			ColorR = this.ColorR,
			ColorG = this.ColorG,
			ColorB = this.ColorB,
			BlendModeR = this.BlendModeR,
			BlendModeG = this.BlendModeG,
			BlendModeB = this.BlendModeB,
			IsRaw = this.IsRaw
		};
	}

	// Token: 0x0400171A RID: 5914
	public BundleInfo bInfo;

	// Token: 0x0400171B RID: 5915
	public string AssetName;

	// Token: 0x0400171C RID: 5916
	public int ItemID;

	// Token: 0x0400171D RID: 5917
	public string ColorR;

	// Token: 0x0400171E RID: 5918
	public string ColorG;

	// Token: 0x0400171F RID: 5919
	public string ColorB;

	// Token: 0x04001720 RID: 5920
	public byte BlendModeR;

	// Token: 0x04001721 RID: 5921
	public byte BlendModeG;

	// Token: 0x04001722 RID: 5922
	public byte BlendModeB;

	// Token: 0x04001723 RID: 5923
	public bool IsRaw;
}
