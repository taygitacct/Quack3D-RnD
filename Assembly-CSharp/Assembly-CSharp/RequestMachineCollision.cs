using System;

// Token: 0x02000456 RID: 1110
public class RequestMachineCollision : Request
{
	// Token: 0x060020D8 RID: 8408 RVA: 0x000C9904 File Offset: 0x000C7B04
	public RequestMachineCollision()
	{
		this.type = 19;
		this.cmd = 13;
	}

	// Token: 0x060020D9 RID: 8409 RVA: 0x000C991C File Offset: 0x000C7B1C
	public RequestMachineCollision(int id, bool isDb = false)
	{
		this.type = 19;
		this.cmd = 13;
		this.ID = id;
		this.isDb = isDb;
	}

	// Token: 0x04001B91 RID: 7057
	public int ID;

	// Token: 0x04001B92 RID: 7058
	public bool isDb;
}
