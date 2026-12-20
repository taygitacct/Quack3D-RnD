using System;

// Token: 0x0200049B RID: 1179
public class RequestUpdateNPCEvents : Request
{
	// Token: 0x0600212C RID: 8492 RVA: 0x000CA2DC File Offset: 0x000C84DC
	public RequestUpdateNPCEvents(int SpawnID, string Events)
	{
		this.type = 46;
		this.cmd = 37;
		this.SpawnID = SpawnID;
		this.Events = Events;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
	}

	// Token: 0x04001CBA RID: 7354
	public int SpawnID;

	// Token: 0x04001CBB RID: 7355
	public string Events;

	// Token: 0x04001CBC RID: 7356
	public string Source;

	// Token: 0x04001CBD RID: 7357
	public string Agent;

	// Token: 0x04001CBE RID: 7358
	public string Summary;
}
