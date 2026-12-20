using System;

// Token: 0x0200049E RID: 1182
public class RequestUpdateRequirements : Request
{
	// Token: 0x0600212F RID: 8495 RVA: 0x000CA398 File Offset: 0x000C8598
	public RequestUpdateRequirements(int SpawnID, string Requirements)
	{
		this.type = 46;
		this.cmd = 23;
		this.SpawnID = SpawnID;
		this.Requirements = Requirements;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
	}

	// Token: 0x04001CC7 RID: 7367
	public int SpawnID;

	// Token: 0x04001CC8 RID: 7368
	public string Requirements;

	// Token: 0x04001CC9 RID: 7369
	public string Source;

	// Token: 0x04001CCA RID: 7370
	public string Agent;

	// Token: 0x04001CCB RID: 7371
	public string Summary;
}
