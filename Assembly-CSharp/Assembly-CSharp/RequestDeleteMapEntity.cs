using System;

// Token: 0x02000426 RID: 1062
public class RequestDeleteMapEntity : Request
{
	// Token: 0x0600209A RID: 8346 RVA: 0x000C91CE File Offset: 0x000C73CE
	public RequestDeleteMapEntity(int ID)
	{
		this.type = 46;
		this.cmd = 27;
		this.ID = ID;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
	}

	// Token: 0x04001B24 RID: 6948
	public int ID;

	// Token: 0x04001B25 RID: 6949
	public string Source;

	// Token: 0x04001B26 RID: 6950
	public string Agent;

	// Token: 0x04001B27 RID: 6951
	public string Summary;
}
