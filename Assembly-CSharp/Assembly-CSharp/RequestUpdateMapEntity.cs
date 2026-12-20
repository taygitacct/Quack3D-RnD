using System;

// Token: 0x0200049A RID: 1178
public class RequestUpdateMapEntity : Request
{
	// Token: 0x0600212B RID: 8491 RVA: 0x000CA270 File Offset: 0x000C8470
	public RequestUpdateMapEntity(MapEntityTypes MType, string Data, int MapEntityID, bool MoveToMe, ComMapEntity entity = null)
	{
		this.type = 46;
		this.cmd = 29;
		this.MType = MType;
		this.Data = Data;
		this.MapEntityID = MapEntityID;
		this.MoveToMe = MoveToMe;
		this.entity = entity;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
	}

	// Token: 0x04001CB2 RID: 7346
	public MapEntityTypes MType;

	// Token: 0x04001CB3 RID: 7347
	public string Data;

	// Token: 0x04001CB4 RID: 7348
	public int MapEntityID;

	// Token: 0x04001CB5 RID: 7349
	public bool MoveToMe;

	// Token: 0x04001CB6 RID: 7350
	public ComMapEntity entity;

	// Token: 0x04001CB7 RID: 7351
	public string Source;

	// Token: 0x04001CB8 RID: 7352
	public string Agent;

	// Token: 0x04001CB9 RID: 7353
	public string Summary;
}
