using System;

// Token: 0x0200050F RID: 1295
public class ResponseMachineCinematic : Response
{
	// Token: 0x060021C4 RID: 8644 RVA: 0x000CB42A File Offset: 0x000C962A
	public ResponseMachineCinematic(string name)
	{
		this.type = 19;
		this.cmd = 27;
		this.Name = name;
	}

	// Token: 0x04001EA0 RID: 7840
	public string Name;
}
