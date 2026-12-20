using System;

// Token: 0x02000433 RID: 1075
public class RequestEntityGender : Request
{
	// Token: 0x060020AB RID: 8363 RVA: 0x000C9416 File Offset: 0x000C7616
	public RequestEntityGender()
	{
		this.type = 17;
		this.cmd = 24;
	}

	// Token: 0x04001B57 RID: 6999
	public string gender;
}
