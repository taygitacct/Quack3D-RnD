using System;

// Token: 0x0200079E RID: 1950
public class WebApiResponseLogin : WebApiResponse
{
	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x060037F3 RID: 14323 RVA: 0x00184946 File Offset: 0x00182B46
	public override bool Success
	{
		get
		{
			return this.Error == 0 && this.Account != null;
		}
	}

	// Token: 0x060037F4 RID: 14324 RVA: 0x0018495B File Offset: 0x00182B5B
	public bool HasStandardErrorActions()
	{
		if (base.HasError(WebApiResponse.Error_Basic))
		{
			BusyDialog.Close();
			Loader.close();
			MessageBox.Show("Unable to Login", this.Message, null);
			return true;
		}
		return false;
	}

	// Token: 0x0400362C RID: 13868
	public static int SharedError_InvalidClientVersion = 100;

	// Token: 0x0400362D RID: 13869
	public Account Account;
}
