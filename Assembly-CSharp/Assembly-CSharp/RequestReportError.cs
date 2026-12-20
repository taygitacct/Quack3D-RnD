using System;

// Token: 0x02000481 RID: 1153
public class RequestReportError : Request
{
	// Token: 0x06002110 RID: 8464 RVA: 0x000C9F24 File Offset: 0x000C8124
	public RequestReportError()
	{
		this.type = 27;
		this.cmd = 3;
		this.Title = "";
		this.Message = "";
		this.StackTrace = "";
		this.Context = "";
		this.Form = "";
	}

	// Token: 0x04001BD2 RID: 7122
	public int UserID;

	// Token: 0x04001BD3 RID: 7123
	public int CharID;

	// Token: 0x04001BD4 RID: 7124
	public int ClientID;

	// Token: 0x04001BD5 RID: 7125
	public int DevBuild;

	// Token: 0x04001BD6 RID: 7126
	public string ClientDisplayVersion;

	// Token: 0x04001BD7 RID: 7127
	public string DeviceUniqueIdentifier;

	// Token: 0x04001BD8 RID: 7128
	public string Title;

	// Token: 0x04001BD9 RID: 7129
	public string Message;

	// Token: 0x04001BDA RID: 7130
	public string StackTrace;

	// Token: 0x04001BDB RID: 7131
	public string Context;

	// Token: 0x04001BDC RID: 7132
	public string Form;
}
