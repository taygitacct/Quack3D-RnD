using System;

// Token: 0x020004B6 RID: 1206
public class ResponseCellAdd : Response
{
	// Token: 0x0600214E RID: 8526 RVA: 0x000CA729 File Offset: 0x000C8929
	public ResponseCellAdd(ComEntity entity)
	{
		this.type = 8;
		this.cmd = 2;
		this.areaID = entity.areaID;
		this.cellID = entity.cellID;
		this.entity = entity;
	}

	// Token: 0x04001CFE RID: 7422
	public int areaID;

	// Token: 0x04001CFF RID: 7423
	public int cellID;

	// Token: 0x04001D00 RID: 7424
	public ComEntity entity;
}
