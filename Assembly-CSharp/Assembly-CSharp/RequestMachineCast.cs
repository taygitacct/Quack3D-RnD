using System;

// Token: 0x02000454 RID: 1108
public class RequestMachineCast : Request
{
	// Token: 0x060020D4 RID: 8404 RVA: 0x000C989A File Offset: 0x000C7A9A
	public RequestMachineCast()
	{
		this.type = 19;
		this.cmd = 6;
	}

	// Token: 0x060020D5 RID: 8405 RVA: 0x000C98B1 File Offset: 0x000C7AB1
	public RequestMachineCast(int id)
	{
		this.type = 19;
		this.cmd = 6;
		this.ID = id;
	}

	// Token: 0x04001B8F RID: 7055
	public int ID;
}
