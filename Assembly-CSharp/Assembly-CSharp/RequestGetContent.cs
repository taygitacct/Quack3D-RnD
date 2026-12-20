using System;

// Token: 0x020003ED RID: 1005
public class RequestGetContent : Request
{
	// Token: 0x06002057 RID: 8279 RVA: 0x000C88EE File Offset: 0x000C6AEE
	public RequestGetContent(string Kind, int ID, int Seq)
	{
		this.type = 46;
		this.cmd = 93;
		this.Kind = Kind;
		this.ID = ID;
		this.Seq = Seq;
	}

	// Token: 0x04001A4F RID: 6735
	public string Kind;

	// Token: 0x04001A50 RID: 6736
	public int ID;

	// Token: 0x04001A51 RID: 6737
	public int Seq;

	// Token: 0x04001A52 RID: 6738
	public string Filter;
}
