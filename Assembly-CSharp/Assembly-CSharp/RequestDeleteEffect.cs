using System;

// Token: 0x02000424 RID: 1060
public class RequestDeleteEffect : Request
{
	// Token: 0x06002098 RID: 8344 RVA: 0x000C9120 File Offset: 0x000C7320
	public RequestDeleteEffect(int EffectID)
	{
		this.type = 46;
		this.cmd = 59;
		this.EffectID = EffectID;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
		this.BaseHash = SpellEditorBridge.WriteBaseHash;
	}

	// Token: 0x04001B1A RID: 6938
	public int EffectID;

	// Token: 0x04001B1B RID: 6939
	public string Source;

	// Token: 0x04001B1C RID: 6940
	public string Agent;

	// Token: 0x04001B1D RID: 6941
	public string Summary;

	// Token: 0x04001B1E RID: 6942
	public string BaseHash;
}
