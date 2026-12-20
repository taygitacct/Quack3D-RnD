using System;

// Token: 0x020002A4 RID: 676
public class ErrorObject
{
	// Token: 0x17000295 RID: 661
	// (get) Token: 0x060014C4 RID: 5316 RVA: 0x0007D8BA File Offset: 0x0007BABA
	public string Title
	{
		get
		{
			return this.title;
		}
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x060014C5 RID: 5317 RVA: 0x0007D8C2 File Offset: 0x0007BAC2
	public string Message
	{
		get
		{
			return this.message;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0007D8CA File Offset: 0x0007BACA
	public string StackTrace
	{
		get
		{
			return this.stackTrace;
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x060014C7 RID: 5319 RVA: 0x0007D8D2 File Offset: 0x0007BAD2
	public string Context
	{
		get
		{
			return this.context;
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0007D8DA File Offset: 0x0007BADA
	public string Form
	{
		get
		{
			return this.form;
		}
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x0007D8E4 File Offset: 0x0007BAE4
	public ErrorObject(string title, string message, string stackTrace, string context, string form)
	{
		this.title = ((title != null) ? title : "");
		this.message = ((message != null) ? message : "");
		this.stackTrace = ((stackTrace != null) ? stackTrace : "");
		this.context = ((context != null) ? context : "");
		this.form = ((form != null) ? form : "");
	}

	// Token: 0x04000EF1 RID: 3825
	private string title;

	// Token: 0x04000EF2 RID: 3826
	private string message;

	// Token: 0x04000EF3 RID: 3827
	private string stackTrace;

	// Token: 0x04000EF4 RID: 3828
	private string form;

	// Token: 0x04000EF5 RID: 3829
	private string context;
}
