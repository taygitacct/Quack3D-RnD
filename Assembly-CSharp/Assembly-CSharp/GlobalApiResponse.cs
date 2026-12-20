using System;

// Token: 0x0200005B RID: 91
public class GlobalApiResponse
{
	// Token: 0x17000037 RID: 55
	// (get) Token: 0x06000243 RID: 579 RVA: 0x0000F6A6 File Offset: 0x0000D8A6
	public virtual bool Success
	{
		get
		{
			return this.Error == 0;
		}
	}

	// Token: 0x06000244 RID: 580 RVA: 0x0000F6B1 File Offset: 0x0000D8B1
	public bool HasError(int checkError)
	{
		return this.Error == checkError;
	}

	// Token: 0x040001B7 RID: 439
	public static int Error_Basic = 1;

	// Token: 0x040001B8 RID: 440
	public int Error;

	// Token: 0x040001B9 RID: 441
	public string Message;
}
