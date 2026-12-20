using System;

// Token: 0x020003F7 RID: 1015
public class RequestReloadContent : Request
{
	// Token: 0x06002061 RID: 8289 RVA: 0x000C8AEC File Offset: 0x000C6CEC
	public RequestReloadContent(string Kinds, int Seq)
	{
		this.type = 46;
		this.cmd = 103;
		this.Kinds = Kinds;
		this.Seq = Seq;
	}

	// Token: 0x04001A85 RID: 6789
	public string Kinds;

	// Token: 0x04001A86 RID: 6790
	public int Seq;
}
