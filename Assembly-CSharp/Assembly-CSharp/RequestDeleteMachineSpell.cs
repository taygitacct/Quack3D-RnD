using System;

// Token: 0x02000425 RID: 1061
public class RequestDeleteMachineSpell : Request
{
	// Token: 0x06002099 RID: 8345 RVA: 0x000C9178 File Offset: 0x000C7378
	public RequestDeleteMachineSpell(int SpellID)
	{
		this.type = 46;
		this.cmd = 51;
		this.SpellID = SpellID;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
		this.BaseHash = SpellEditorBridge.WriteBaseHash;
	}

	// Token: 0x04001B1F RID: 6943
	public int SpellID;

	// Token: 0x04001B20 RID: 6944
	public string Source;

	// Token: 0x04001B21 RID: 6945
	public string Agent;

	// Token: 0x04001B22 RID: 6946
	public string Summary;

	// Token: 0x04001B23 RID: 6947
	public string BaseHash;
}
