using System;

// Token: 0x0200048D RID: 1165
public class RequestSaveMachineSpell : Request
{
	// Token: 0x0600211C RID: 8476 RVA: 0x000CA048 File Offset: 0x000C8248
	public RequestSaveMachineSpell(string Data)
	{
		this.type = 46;
		this.cmd = 49;
		this.Data = Data;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
		this.BaseHash = SpellEditorBridge.WriteBaseHash;
	}

	// Token: 0x04001C71 RID: 7281
	public string Data;

	// Token: 0x04001C72 RID: 7282
	public string Source;

	// Token: 0x04001C73 RID: 7283
	public string Agent;

	// Token: 0x04001C74 RID: 7284
	public string Summary;

	// Token: 0x04001C75 RID: 7285
	public string BaseHash;
}
