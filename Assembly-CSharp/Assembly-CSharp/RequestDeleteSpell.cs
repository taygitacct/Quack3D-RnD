using System;

// Token: 0x0200042A RID: 1066
public class RequestDeleteSpell : Request
{
	// Token: 0x0600209E RID: 8350 RVA: 0x000C9278 File Offset: 0x000C7478
	public RequestDeleteSpell(int SpellID)
	{
		this.type = 46;
		this.cmd = 45;
		this.SpellID = SpellID;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
		this.BaseHash = SpellEditorBridge.WriteBaseHash;
	}

	// Token: 0x04001B2D RID: 6957
	public int SpellID;

	// Token: 0x04001B2E RID: 6958
	public string Source;

	// Token: 0x04001B2F RID: 6959
	public string Agent;

	// Token: 0x04001B30 RID: 6960
	public string Summary;

	// Token: 0x04001B31 RID: 6961
	public string BaseHash;
}
