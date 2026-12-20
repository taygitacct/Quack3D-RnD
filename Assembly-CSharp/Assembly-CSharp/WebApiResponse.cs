using System;

// Token: 0x02000799 RID: 1945
public class WebApiResponse
{
	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x060037E8 RID: 14312 RVA: 0x001848E2 File Offset: 0x00182AE2
	public virtual bool Success
	{
		get
		{
			return this.Error == 0;
		}
	}

	// Token: 0x060037E9 RID: 14313 RVA: 0x001848ED File Offset: 0x00182AED
	public bool HasError(int checkError)
	{
		return this.Error == checkError;
	}

	// Token: 0x04003625 RID: 13861
	public static int Error_Basic = 1;

	// Token: 0x04003626 RID: 13862
	public int Error;

	// Token: 0x04003627 RID: 13863
	public string Message;
}
