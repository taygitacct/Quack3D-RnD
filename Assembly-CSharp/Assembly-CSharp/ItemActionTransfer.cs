using System;

// Token: 0x0200030E RID: 782
public class ItemActionTransfer : ItemAction
{
	// Token: 0x060019EB RID: 6635 RVA: 0x000A4D0C File Offset: 0x000A2F0C
	public ItemActionTransfer(int mapID, int cellID, int spawnID) : base(ItemActionType.Transfer)
	{
		this.MapID = mapID;
		this.CellID = cellID;
		this.SpawnID = spawnID;
	}

	// Token: 0x04001369 RID: 4969
	public int MapID;

	// Token: 0x0400136A RID: 4970
	public int CellID;

	// Token: 0x0400136B RID: 4971
	public int SpawnID;
}
