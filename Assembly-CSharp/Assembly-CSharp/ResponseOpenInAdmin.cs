using System;

// Token: 0x02000533 RID: 1331
public class ResponseOpenInAdmin : Response
{
	// Token: 0x060021F3 RID: 8691 RVA: 0x000CB96A File Offset: 0x000C9B6A
	public ResponseOpenInAdmin(string URL)
	{
		this.type = 46;
		this.cmd = 21;
		this.URL = URL;
	}

	// Token: 0x04001EFD RID: 7933
	public string URL;
}
