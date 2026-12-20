using System;

// Token: 0x020003EE RID: 1006
public class ResponseGetContent : Response
{
	// Token: 0x06002058 RID: 8280 RVA: 0x000C891B File Offset: 0x000C6B1B
	public ResponseGetContent()
	{
		this.type = 46;
		this.cmd = 94;
	}

	// Token: 0x04001A53 RID: 6739
	public bool Ok;

	// Token: 0x04001A54 RID: 6740
	public string Message;

	// Token: 0x04001A55 RID: 6741
	public string Kind;

	// Token: 0x04001A56 RID: 6742
	public int ID;

	// Token: 0x04001A57 RID: 6743
	public int Seq;

	// Token: 0x04001A58 RID: 6744
	public string Data;

	// Token: 0x04001A59 RID: 6745
	public string Hash;
}
