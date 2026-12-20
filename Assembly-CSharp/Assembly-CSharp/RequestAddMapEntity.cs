using System;

// Token: 0x0200040E RID: 1038
public class RequestAddMapEntity : Request
{
	// Token: 0x0600207C RID: 8316 RVA: 0x000C8D8C File Offset: 0x000C6F8C
	public RequestAddMapEntity(MapEntityTypes MType, string Data, float PosX, float PosY, float PosZ, float RotY, float RotX = 0f, float RotZ = 0f)
	{
		this.type = 46;
		this.cmd = 25;
		this.MType = MType;
		this.Data = Data;
		this.Source = SpellEditorBridge.WriteSource;
		this.Agent = SpellEditorBridge.WriteAgent;
		this.Summary = SpellEditorBridge.WriteSummary;
		this.PosX = PosX;
		this.PosY = PosY;
		this.PosZ = PosZ;
		this.RotX = RotX;
		this.RotY = RotY;
		this.RotZ = RotZ;
	}

	// Token: 0x04001AD5 RID: 6869
	public MapEntityTypes MType;

	// Token: 0x04001AD6 RID: 6870
	public string Data;

	// Token: 0x04001AD7 RID: 6871
	public float PosX;

	// Token: 0x04001AD8 RID: 6872
	public float PosY;

	// Token: 0x04001AD9 RID: 6873
	public float PosZ;

	// Token: 0x04001ADA RID: 6874
	public float RotX;

	// Token: 0x04001ADB RID: 6875
	public float RotY;

	// Token: 0x04001ADC RID: 6876
	public float RotZ;

	// Token: 0x04001ADD RID: 6877
	public string Source;

	// Token: 0x04001ADE RID: 6878
	public string Agent;

	// Token: 0x04001ADF RID: 6879
	public string Summary;
}
