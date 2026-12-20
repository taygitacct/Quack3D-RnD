using System;
using UnityEngine;

// Token: 0x0200078E RID: 1934
public class WebApiRequestAddLoginAQ3D : WebApiRequest
{
	// Token: 0x060037D2 RID: 14290 RVA: 0x00184401 File Offset: 0x00182601
	public WebApiRequestAddLoginAQ3D(string email, string password, string appleJWT)
	{
		this._email = email;
		this._password = password;
		this._appleJWT = appleJWT;
	}

	// Token: 0x060037D3 RID: 14291 RVA: 0x00184420 File Offset: 0x00182620
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("Email", Util.Base64Encode(this._email));
		wwwform.AddField("Password", Util.Base64Encode(this._password));
		wwwform.AddField("AppleJWT", this._appleJWT);
		return wwwform;
	}

	// Token: 0x040035D8 RID: 13784
	private const string PARAM_EMAIL = "Email";

	// Token: 0x040035D9 RID: 13785
	private const string PARAM_PASSWORD = "Password";

	// Token: 0x040035DA RID: 13786
	private const string PARAM_APPLE_JWT = "AppleJWT";

	// Token: 0x040035DB RID: 13787
	private string _email;

	// Token: 0x040035DC RID: 13788
	private string _password;

	// Token: 0x040035DD RID: 13789
	private string _appleJWT;
}
