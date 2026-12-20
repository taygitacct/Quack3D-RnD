using System;
using UnityEngine;

// Token: 0x02000791 RID: 1937
public class WebApiRequestCreateUserLoginAQ3D : WebApiRequest
{
	// Token: 0x060037D8 RID: 14296 RVA: 0x00184550 File Offset: 0x00182750
	public WebApiRequestCreateUserLoginAQ3D(string email, string password, int guestAction, bool optIn, string linkSource = "")
	{
		this._email = email;
		this._password = password;
		this._guestAction = guestAction;
		this._linkSource = linkSource;
		this._optIn = optIn;
	}

	// Token: 0x060037D9 RID: 14297 RVA: 0x00184580 File Offset: 0x00182780
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("Email", Util.Base64Encode(this._email));
		wwwform.AddField("Password", Util.Base64Encode(this._password));
		wwwform.AddField("BuildPlatform", (int)BuildPlatform.Get);
		wwwform.AddField("BitOptIn", this._optIn.ToString());
		wwwform.AddField("LinkSource", this._linkSource);
		if (LoginManager.HasGuestGuid() && !LoginManager.HasRealAccount())
		{
			wwwform.AddField("GuestAction", this._guestAction);
			wwwform.AddField("GuestToken", LoginManager.GetGuestGuid());
		}
		return wwwform;
	}

	// Token: 0x040035EC RID: 13804
	private const string PARAM_EMAIL = "Email";

	// Token: 0x040035ED RID: 13805
	private const string PARAM_PASSWORD = "Password";

	// Token: 0x040035EE RID: 13806
	private const string PARAM_BUILD_PLATFORM = "BuildPlatform";

	// Token: 0x040035EF RID: 13807
	private const string PARAM_GUEST_TOKEN = "GuestToken";

	// Token: 0x040035F0 RID: 13808
	private const string PARAM_GUEST_ACTION = "GuestAction";

	// Token: 0x040035F1 RID: 13809
	private const string PARAM_LINK_SOURCE = "LinkSource";

	// Token: 0x040035F2 RID: 13810
	private const string PARAM_BIT_OPT_IN = "BitOptIn";

	// Token: 0x040035F3 RID: 13811
	private string _email;

	// Token: 0x040035F4 RID: 13812
	private string _password;

	// Token: 0x040035F5 RID: 13813
	private int _guestAction;

	// Token: 0x040035F6 RID: 13814
	private string _linkSource;

	// Token: 0x040035F7 RID: 13815
	private bool _optIn;
}
