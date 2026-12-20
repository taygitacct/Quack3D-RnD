using System;

// Token: 0x020003CE RID: 974
public class ApiError
{
	// Token: 0x06001FA7 RID: 8103 RVA: 0x000C41D8 File Offset: 0x000C23D8
	public ApiError(ApiErrorCode code, string str)
	{
		this.Code = (int)code;
		this.Message = str;
	}

	// Token: 0x06001FA8 RID: 8104 RVA: 0x000C41F9 File Offset: 0x000C23F9
	public override string ToString()
	{
		return "Error " + this.Code.ToString() + ": " + this.Message;
	}

	// Token: 0x040018E0 RID: 6368
	public int Code;

	// Token: 0x040018E1 RID: 6369
	public string Message = "";
}
