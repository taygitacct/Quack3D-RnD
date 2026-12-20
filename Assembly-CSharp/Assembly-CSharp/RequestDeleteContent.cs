using System;
using System.Collections.Generic;

// Token: 0x020003F3 RID: 1011
public class RequestDeleteContent : Request
{
	// Token: 0x0600205D RID: 8285 RVA: 0x000C8A08 File Offset: 0x000C6C08
	public RequestDeleteContent(string Kind, int Seq)
	{
		this.type = 46;
		this.cmd = 99;
		this.Kind = Kind;
		this.Seq = Seq;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
	}

	// Token: 0x04001A72 RID: 6770
	public string Kind;

	// Token: 0x04001A73 RID: 6771
	public List<ComContentItem> Items = new List<ComContentItem>();

	// Token: 0x04001A74 RID: 6772
	public int Seq;

	// Token: 0x04001A75 RID: 6773
	public string Source;

	// Token: 0x04001A76 RID: 6774
	public string Agent;

	// Token: 0x04001A77 RID: 6775
	public string Summary;
}
