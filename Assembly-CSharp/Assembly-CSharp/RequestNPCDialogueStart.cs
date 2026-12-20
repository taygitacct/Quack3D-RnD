using System;

// Token: 0x02000469 RID: 1129
public class RequestNPCDialogueStart : Request
{
	// Token: 0x060020F4 RID: 8436 RVA: 0x000C9BFF File Offset: 0x000C7DFF
	public RequestNPCDialogueStart()
	{
		this.type = 18;
		this.cmd = 3;
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x000C9C16 File Offset: 0x000C7E16
	public RequestNPCDialogueStart(int spawnID, bool objective)
	{
		this.type = 18;
		this.cmd = 3;
		this.spawnID = spawnID;
		this.objective = objective;
	}

	// Token: 0x04001BB3 RID: 7091
	public int spawnID;

	// Token: 0x04001BB4 RID: 7092
	public bool objective;
}
