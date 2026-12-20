using System;

// Token: 0x020007A1 RID: 1953
public class WebApiResponseLoginFacebook : WebApiResponseLogin
{
	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x060037FA RID: 14330 RVA: 0x001849B1 File Offset: 0x00182BB1
	public string CharacterName
	{
		get
		{
			return this.Message;
		}
	}

	// Token: 0x04003631 RID: 13873
	public static int FacebookError_InvalidAccessToken = 2;

	// Token: 0x04003632 RID: 13874
	public static int FacebookError_GraphDidNotReturnValidEmail = 3;

	// Token: 0x04003633 RID: 13875
	public static int FacebookError_AskUserIntentionForAQ3DAccount = 4;

	// Token: 0x04003634 RID: 13876
	public static int FacebookError_HasNotAcceptedTOS = 5;
}
