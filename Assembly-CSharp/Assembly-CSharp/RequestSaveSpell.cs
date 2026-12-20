using System;

// Token: 0x02000491 RID: 1169
public class RequestSaveSpell : Request
{
	// Token: 0x06002120 RID: 8480 RVA: 0x000CA0E4 File Offset: 0x000C82E4
	public RequestSaveSpell(string Data)
	{
		this.type = 46;
		this.cmd = 43;
		this.Data = Data;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
		this.BaseHash = SpellEditorBridge.WriteBaseHash;
	}

	// Token: 0x04001C98 RID: 7320
	public string Data;

	// Token: 0x04001C99 RID: 7321
	public string Source;

	// Token: 0x04001C9A RID: 7322
	public string Agent;

	// Token: 0x04001C9B RID: 7323
	public string Summary;

	// Token: 0x04001C9C RID: 7324
	public string BaseHash;
}
