using System;
using UnityEngine;

// Token: 0x0200078F RID: 1935
public class WebApiRequestConnectGuestToLoginAQ3D : WebApiRequest
{
	// Token: 0x060037D4 RID: 14292 RVA: 0x0018446F File Offset: 0x0018266F
	public WebApiRequestConnectGuestToLoginAQ3D(string email, string password, bool optIn, string guestToken)
	{
		this._email = email;
		this._password = password;
		this._optIn = optIn;
		this._guestToken = guestToken;
	}

	// Token: 0x060037D5 RID: 14293 RVA: 0x00184494 File Offset: 0x00182694
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("Email", Util.Base64Encode(this._email));
		wwwform.AddField("Password", Util.Base64Encode(this._password));
		wwwform.AddField("BitOptIn", this._optIn.ToString());
		wwwform.AddField("GuestToken", this._guestToken);
		return wwwform;
	}

	// Token: 0x040035DE RID: 13790
	private const string PARAM_EMAIL = "Email";

	// Token: 0x040035DF RID: 13791
	private const string PARAM_PASSWORD = "Password";

	// Token: 0x040035E0 RID: 13792
	private const string PARAM_GUEST_TOKEN = "GuestToken";

	// Token: 0x040035E1 RID: 13793
	private const string PARAM_BIT_OPT_IN = "BitOptIn";

	// Token: 0x040035E2 RID: 13794
	private string _email;

	// Token: 0x040035E3 RID: 13795
	private string _password;

	// Token: 0x040035E4 RID: 13796
	private string _guestToken;

	// Token: 0x040035E5 RID: 13797
	private bool _optIn;
}
