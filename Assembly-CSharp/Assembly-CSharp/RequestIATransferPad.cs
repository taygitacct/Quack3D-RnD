using System;

// Token: 0x02000447 RID: 1095
public class RequestIATransferPad : Request
{
	// Token: 0x060020C4 RID: 8388 RVA: 0x000C96D1 File Offset: 0x000C78D1
	public RequestIATransferPad()
	{
		this.type = 19;
		this.cmd = 1;
	}

	// Token: 0x04001B7A RID: 7034
	public string UniqueID;

	// Token: 0x04001B7B RID: 7035
	public int AreaID;

	// Token: 0x04001B7C RID: 7036
	public int CellID;

	// Token: 0x04001B7D RID: 7037
	public int SpawnID;
}
