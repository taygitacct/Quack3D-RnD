using System;
using System.Collections.Generic;

// Token: 0x0200041F RID: 1055
public class RequestCmd : Request
{
	// Token: 0x06002094 RID: 8340 RVA: 0x000C90A4 File Offset: 0x000C72A4
	public RequestCmd()
	{
		this.type = 9;
	}

	// Token: 0x04001AFB RID: 6907
	public List<string> args = new List<string>();

	// Token: 0x04001AFC RID: 6908
	public Entity.Type etype;

	// Token: 0x04001AFD RID: 6909
	public int eID;

	// Token: 0x04001AFE RID: 6910
	public int questID;

	// Token: 0x04001AFF RID: 6911
	public int objectiveID;
}
