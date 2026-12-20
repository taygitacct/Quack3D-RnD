using System;

// Token: 0x020003EF RID: 1007
public class RequestSearchContent : Request
{
	// Token: 0x06002059 RID: 8281 RVA: 0x000C8933 File Offset: 0x000C6B33
	public RequestSearchContent(string Kind, string Query, string Filter, int Page, int Seq)
	{
		this.type = 46;
		this.cmd = 95;
		this.Kind = Kind;
		this.Query = Query;
		this.Filter = Filter;
		this.Page = Page;
		this.Seq = Seq;
	}

	// Token: 0x04001A5A RID: 6746
	public string Kind;

	// Token: 0x04001A5B RID: 6747
	public string Query;

	// Token: 0x04001A5C RID: 6748
	public string Filter;

	// Token: 0x04001A5D RID: 6749
	public int Page;

	// Token: 0x04001A5E RID: 6750
	public int Seq;
}
