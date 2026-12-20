using System;
using UnityEngine;

// Token: 0x02000793 RID: 1939
public class WebApiRequestLoginAQ3D : WebApiRequestLogin
{
	// Token: 0x060037DC RID: 14300 RVA: 0x00184665 File Offset: 0x00182865
	public WebApiRequestLoginAQ3D(string email, string password)
	{
		this._email = email;
		this._password = password;
	}

	// Token: 0x060037DD RID: 14301 RVA: 0x0018467B File Offset: 0x0018287B
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwformWithStandardParams = base.GetWWWFormWithStandardParams();
		wwwformWithStandardParams.AddField("Email", Util.Base64Encode(this._email));
		wwwformWithStandardParams.AddField("Password", Util.Base64Encode(this._password));
		return wwwformWithStandardParams;
	}

	// Token: 0x040035FB RID: 13819
	private const string PARAM_EMAIL = "Email";

	// Token: 0x040035FC RID: 13820
	private const string PARAM_PASSWORD = "Password";

	// Token: 0x040035FD RID: 13821
	private string _email;

	// Token: 0x040035FE RID: 13822
	private string _password;
}
