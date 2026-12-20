using System;

// Token: 0x02000431 RID: 1073
public class RequestEmote : Request
{
	// Token: 0x060020A8 RID: 8360 RVA: 0x000C93DF File Offset: 0x000C75DF
	public RequestEmote()
	{
		this.type = 21;
	}

	// Token: 0x060020A9 RID: 8361 RVA: 0x000C93EF File Offset: 0x000C75EF
	public RequestEmote(int em)
	{
		this.type = 21;
		this.em = em;
	}

	// Token: 0x04001B56 RID: 6998
	public int em;
}
