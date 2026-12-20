using System;

// Token: 0x02000408 RID: 1032
public class RequestGetEngineRequests : Request
{
	// Token: 0x06002072 RID: 8306 RVA: 0x000C8CC3 File Offset: 0x000C6EC3
	public RequestGetEngineRequests(string Query, string Category, int Page)
	{
		this.type = 46;
		this.cmd = 91;
		this.Query = Query;
		this.Category = Category;
		this.Page = Page;
	}

	// Token: 0x04001AC6 RID: 6854
	public string Query;

	// Token: 0x04001AC7 RID: 6855
	public string Category;

	// Token: 0x04001AC8 RID: 6856
	public int Page;
}
