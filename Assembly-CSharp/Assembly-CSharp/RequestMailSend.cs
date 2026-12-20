using System;

// Token: 0x0200045F RID: 1119
public class RequestMailSend : Request
{
	// Token: 0x060020E8 RID: 8424 RVA: 0x000C9ADD File Offset: 0x000C7CDD
	public RequestMailSend()
	{
		this.type = 51;
		this.cmd = 2;
	}

	// Token: 0x04001BA0 RID: 7072
	public string recipient;

	// Token: 0x04001BA1 RID: 7073
	public string subject;

	// Token: 0x04001BA2 RID: 7074
	public string message;
}
