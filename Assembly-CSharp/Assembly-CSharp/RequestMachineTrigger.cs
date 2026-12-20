using System;

// Token: 0x0200045C RID: 1116
public class RequestMachineTrigger : Request
{
	// Token: 0x060020E4 RID: 8420 RVA: 0x000C9A71 File Offset: 0x000C7C71
	public RequestMachineTrigger()
	{
		this.type = 19;
		this.cmd = 11;
	}

	// Token: 0x060020E5 RID: 8421 RVA: 0x000C9A89 File Offset: 0x000C7C89
	public RequestMachineTrigger(int id, bool isDBMachineID = false)
	{
		this.type = 19;
		this.cmd = 11;
		this.ID = id;
		this.IsDBMachineID = isDBMachineID;
	}

	// Token: 0x04001B9C RID: 7068
	public int ID;

	// Token: 0x04001B9D RID: 7069
	public bool IsDBMachineID;
}
