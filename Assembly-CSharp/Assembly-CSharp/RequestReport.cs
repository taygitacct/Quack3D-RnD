using System;

// Token: 0x02000480 RID: 1152
public class RequestReport : Request
{
	// Token: 0x0600210F RID: 8463 RVA: 0x000C9EEE File Offset: 0x000C80EE
	public RequestReport(int reportType, int refID, string username, string report, string comment)
	{
		this.type = 23;
		this.ReportType = reportType;
		this.RefID = refID;
		this.UserName = username;
		this.Report = report;
		this.Comment = comment;
	}

	// Token: 0x04001BCD RID: 7117
	public int ReportType;

	// Token: 0x04001BCE RID: 7118
	public int RefID;

	// Token: 0x04001BCF RID: 7119
	public string UserName;

	// Token: 0x04001BD0 RID: 7120
	public string Report;

	// Token: 0x04001BD1 RID: 7121
	public string Comment;
}
