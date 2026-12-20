using System;

// Token: 0x0200048B RID: 1163
public class RequestSaveEffect : Request
{
	// Token: 0x0600211A RID: 8474 RVA: 0x000C9FD8 File Offset: 0x000C81D8
	public RequestSaveEffect(string Data)
	{
		this.type = 46;
		this.cmd = 57;
		this.Data = Data;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
		this.BaseHash = SpellEditorBridge.WriteBaseHash;
	}

	// Token: 0x04001C55 RID: 7253
	public string Data;

	// Token: 0x04001C56 RID: 7254
	public string Source;

	// Token: 0x04001C57 RID: 7255
	public string Agent;

	// Token: 0x04001C58 RID: 7256
	public string Summary;

	// Token: 0x04001C59 RID: 7257
	public string BaseHash;
}
