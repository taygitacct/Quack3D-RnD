using System;

// Token: 0x0200041E RID: 1054
public class RequestClassEquip : Request
{
	// Token: 0x06002093 RID: 8339 RVA: 0x000C908D File Offset: 0x000C728D
	public RequestClassEquip()
	{
		this.type = 26;
		this.cmd = 2;
	}

	// Token: 0x04001AFA RID: 6906
	public int ClassID;
}
