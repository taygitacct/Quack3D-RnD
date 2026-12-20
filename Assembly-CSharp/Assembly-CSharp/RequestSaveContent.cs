using System;
using System.Collections.Generic;

// Token: 0x020003F1 RID: 1009
public class RequestSaveContent : Request
{
	// Token: 0x0600205B RID: 8283 RVA: 0x000C8988 File Offset: 0x000C6B88
	public RequestSaveContent(string Kind, int Seq)
	{
		this.type = 46;
		this.cmd = 97;
		this.Kind = Kind;
		this.Seq = Seq;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
	}

	// Token: 0x04001A67 RID: 6759
	public string Kind;

	// Token: 0x04001A68 RID: 6760
	public List<ComContentItem> Items = new List<ComContentItem>();

	// Token: 0x04001A69 RID: 6761
	public int Seq;

	// Token: 0x04001A6A RID: 6762
	public string Source;

	// Token: 0x04001A6B RID: 6763
	public string Agent;

	// Token: 0x04001A6C RID: 6764
	public string Summary;
}
