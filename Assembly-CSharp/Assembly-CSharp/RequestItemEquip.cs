using System;

// Token: 0x02000449 RID: 1097
public class RequestItemEquip : Request
{
	// Token: 0x060020C6 RID: 8390 RVA: 0x000C9700 File Offset: 0x000C7900
	public RequestItemEquip()
	{
		this.type = 10;
		this.cmd = 1;
	}

	// Token: 0x04001B7E RID: 7038
	public long CharItemID;

	// Token: 0x04001B7F RID: 7039
	public InventoryItem.Equip EquipID;
}
