using System;

// Token: 0x02000414 RID: 1044
public class RequestAreaJoin : Request
{
	// Token: 0x06002083 RID: 8323 RVA: 0x000C8EDA File Offset: 0x000C70DA
	public RequestAreaJoin()
	{
		this.type = 7;
		this.cmd = 1;
	}

	// Token: 0x06002084 RID: 8324 RVA: 0x000C8EF0 File Offset: 0x000C70F0
	public RequestAreaJoin(int id, bool isPrivate, bool enterScaled)
	{
		this.type = 7;
		this.cmd = 1;
		this.IsPrivate = isPrivate;
		this.EnterScaled = enterScaled;
		this.areaID = id;
	}

	// Token: 0x04001AE9 RID: 6889
	public int areaID;

	// Token: 0x04001AEA RID: 6890
	public bool IsPrivate;

	// Token: 0x04001AEB RID: 6891
	public bool EnterScaled;
}
