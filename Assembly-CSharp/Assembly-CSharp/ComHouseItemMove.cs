using System;

// Token: 0x02000376 RID: 886
public class ComHouseItemMove
{
	// Token: 0x06001DB9 RID: 7609 RVA: 0x000B9A01 File Offset: 0x000B7C01
	public ComHouseItemMove Clone()
	{
		return base.MemberwiseClone() as ComHouseItemMove;
	}

	// Token: 0x04001724 RID: 5924
	public int ID;

	// Token: 0x04001725 RID: 5925
	public int PlacerID;

	// Token: 0x04001726 RID: 5926
	public ComVector3 Position;

	// Token: 0x04001727 RID: 5927
	public ComVector3 Rotation;

	// Token: 0x04001728 RID: 5928
	public ComVector3 Scale;

	// Token: 0x04001729 RID: 5929
	public DateTime Timestamp;
}
