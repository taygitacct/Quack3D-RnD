using System;
using UnityEngine;

// Token: 0x02000790 RID: 1936
public class WebApiRequestConnectGuestToLoginFB : WebApiRequest
{
	// Token: 0x060037D6 RID: 14294 RVA: 0x001844F9 File Offset: 0x001826F9
	public WebApiRequestConnectGuestToLoginFB(string accessToken, string fbAuthToken, string guestToken)
	{
		this._fbAccessToken = accessToken;
		this._guestToken = guestToken;
		this._fbAuthenticationToken = fbAuthToken;
	}

	// Token: 0x060037D7 RID: 14295 RVA: 0x00184516 File Offset: 0x00182716
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("FBAccessToken", this._fbAccessToken);
		wwwform.AddField("GuestToken", this._guestToken);
		wwwform.AddField("FBLimitedAuthenticationToken", this._fbAuthenticationToken);
		return wwwform;
	}

	// Token: 0x040035E6 RID: 13798
	private const string PARAM_FB_ACCESS_TOKEN = "FBAccessToken";

	// Token: 0x040035E7 RID: 13799
	private const string PARAM_GUEST_TOKEN = "GuestToken";

	// Token: 0x040035E8 RID: 13800
	private const string PARAM_FB_AUTHENTICATION_TOKEN = "FBLimitedAuthenticationToken";

	// Token: 0x040035E9 RID: 13801
	private string _fbAccessToken;

	// Token: 0x040035EA RID: 13802
	private string _guestToken;

	// Token: 0x040035EB RID: 13803
	private string _fbAuthenticationToken;
}
