using System;

// Token: 0x02000520 RID: 1312
public class ResponseMailSend : Response
{
	// Token: 0x060021DD RID: 8669 RVA: 0x000CB7B1 File Offset: 0x000C99B1
	public ResponseMailSend()
	{
		this.type = 51;
		this.cmd = 2;
	}

	// Token: 0x060021DE RID: 8670 RVA: 0x000CB7C8 File Offset: 0x000C99C8
	public ResponseMailSend(bool success, string message)
	{
		this.type = 51;
		this.cmd = 2;
		this.Success = success;
		this.Message = message;
	}

	// Token: 0x04001ECC RID: 7884
	public bool Success;

	// Token: 0x04001ECD RID: 7885
	public string Message;
}
