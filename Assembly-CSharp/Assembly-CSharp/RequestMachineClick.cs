using System;

// Token: 0x02000455 RID: 1109
public class RequestMachineClick : Request
{
	// Token: 0x060020D6 RID: 8406 RVA: 0x000C98CF File Offset: 0x000C7ACF
	public RequestMachineClick()
	{
		this.type = 19;
		this.cmd = 3;
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x000C98E6 File Offset: 0x000C7AE6
	public RequestMachineClick(int id)
	{
		this.type = 19;
		this.cmd = 3;
		this.ID = id;
	}

	// Token: 0x04001B90 RID: 7056
	public int ID;
}
