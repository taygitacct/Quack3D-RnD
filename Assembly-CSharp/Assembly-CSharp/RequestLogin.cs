using System;

// Token: 0x02000451 RID: 1105
public class RequestLogin : Request
{
	// Token: 0x060020D1 RID: 8401 RVA: 0x000C983D File Offset: 0x000C7A3D
	public RequestLogin()
	{
		this.type = 3;
		this.cmd = Com.CmdNone;
	}

	// Token: 0x04001B8A RID: 7050
	public int id;

	// Token: 0x04001B8B RID: 7051
	public string token;
}
