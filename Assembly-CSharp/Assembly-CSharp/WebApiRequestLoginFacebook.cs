using System;
using UnityEngine;

// Token: 0x02000795 RID: 1941
public class WebApiRequestLoginFacebook : WebApiRequestLogin
{
	// Token: 0x060037E0 RID: 14304 RVA: 0x00184708 File Offset: 0x00182908
	public WebApiRequestLoginFacebook(string fbAccessToken, string fbAuthToken, string guestToken, int aq3dUserID, int intentionForAQ3DAccount = 0, string verifiedAQ3DEmail = "", string verifiedAQ3DPassword = "", string linkSource = "", int acceptedTerms = 0)
	{
		this._guestToken = guestToken;
		this._fbAccessToken = fbAccessToken;
		this._aq3dUserID = aq3dUserID;
		this._intentionForAQ3DAccount = intentionForAQ3DAccount;
		this._verifiedAQ3DEmail = verifiedAQ3DEmail;
		this._verifiedAQ3DPassword = verifiedAQ3DPassword;
		this._linkSource = linkSource;
		this._hasAcceptedTerms = acceptedTerms;
		this._fbAuthenticationToken = fbAuthToken;
	}

	// Token: 0x060037E1 RID: 14305 RVA: 0x00184760 File Offset: 0x00182960
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwformWithStandardParams = base.GetWWWFormWithStandardParams();
		wwwformWithStandardParams.AddField("GuestToken", this._guestToken);
		wwwformWithStandardParams.AddField("FBAccessToken", this._fbAccessToken);
		wwwformWithStandardParams.AddField("AQ3DUserID", this._aq3dUserID);
		wwwformWithStandardParams.AddField("IntentionForAQ3DAccount", this._intentionForAQ3DAccount);
		wwwformWithStandardParams.AddField("VerifiedAQ3DEmail", this._verifiedAQ3DEmail);
		wwwformWithStandardParams.AddField("VerifiedAQ3DPassword", this._verifiedAQ3DPassword);
		wwwformWithStandardParams.AddField("LinkSource", this._linkSource);
		wwwformWithStandardParams.AddField("AcceptedTerms", this._hasAcceptedTerms);
		wwwformWithStandardParams.AddField("FBLimitedAuthenticationToken", this._fbAuthenticationToken);
		return wwwformWithStandardParams;
	}

	// Token: 0x04003605 RID: 13829
	private const string PARAM_GUEST_TOKEN = "GuestToken";

	// Token: 0x04003606 RID: 13830
	private const string PARAM_FB_ACCESS_TOKEN = "FBAccessToken";

	// Token: 0x04003607 RID: 13831
	private const string PARAM_AQ3D_USER_ID = "AQ3DUserID";

	// Token: 0x04003608 RID: 13832
	private const string PARAM_INTENTION_FOR_AQ3D_ACCOUNT = "IntentionForAQ3DAccount";

	// Token: 0x04003609 RID: 13833
	private const string PARAM_VERIFIED_AQ3D_EMAIL = "VerifiedAQ3DEmail";

	// Token: 0x0400360A RID: 13834
	private const string PARAM_VERIFIED_AQ3D_PASSWORD = "VerifiedAQ3DPassword";

	// Token: 0x0400360B RID: 13835
	private const string PARAM_LINK_SOURCE = "LinkSource";

	// Token: 0x0400360C RID: 13836
	private const string PARAM_ACCEPTED_TERMS = "AcceptedTerms";

	// Token: 0x0400360D RID: 13837
	private const string PARAM_FB_AUTHENTICATION_TOKEN = "FBLimitedAuthenticationToken";

	// Token: 0x0400360E RID: 13838
	private int _hasAcceptedTerms;

	// Token: 0x0400360F RID: 13839
	private string _guestToken;

	// Token: 0x04003610 RID: 13840
	private string _fbAccessToken;

	// Token: 0x04003611 RID: 13841
	private int _aq3dUserID;

	// Token: 0x04003612 RID: 13842
	private int _intentionForAQ3DAccount;

	// Token: 0x04003613 RID: 13843
	private string _verifiedAQ3DEmail;

	// Token: 0x04003614 RID: 13844
	private string _verifiedAQ3DPassword;

	// Token: 0x04003615 RID: 13845
	private string _linkSource;

	// Token: 0x04003616 RID: 13846
	private string _fbAuthenticationToken;
}
