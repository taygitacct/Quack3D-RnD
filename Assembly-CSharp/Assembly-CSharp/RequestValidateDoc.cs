using System;

// Token: 0x0200049F RID: 1183
public class RequestValidateDoc : Request
{
	// Token: 0x06002130 RID: 8496 RVA: 0x000CA3EA File Offset: 0x000C85EA
	public RequestValidateDoc(string Kind, string Data)
	{
		this.type = 46;
		this.cmd = 79;
		this.Kind = Kind;
		this.Data = Data;
	}

	// Token: 0x04001CCC RID: 7372
	public string Kind;

	// Token: 0x04001CCD RID: 7373
	public string Data;
}
