using System;
using UnityEngine;

// Token: 0x02000796 RID: 1942
public class WebApiRequestLoginGuest : WebApiRequestLogin
{
	// Token: 0x060037E2 RID: 14306 RVA: 0x0018480C File Offset: 0x00182A0C
	public WebApiRequestLoginGuest(string guestToken, string linkSource, int acceptedTerms = 0)
	{
		this._guestToken = guestToken;
		this._linkSource = linkSource;
		this._hasAcceptedTerms = acceptedTerms;
	}

	// Token: 0x060037E3 RID: 14307 RVA: 0x00184829 File Offset: 0x00182A29
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwformWithStandardParams = base.GetWWWFormWithStandardParams();
		wwwformWithStandardParams.AddField("GuestToken", this._guestToken);
		wwwformWithStandardParams.AddField("LinkSource", this._linkSource);
		wwwformWithStandardParams.AddField("AcceptedTerms", this._hasAcceptedTerms);
		return wwwformWithStandardParams;
	}

	// Token: 0x04003617 RID: 13847
	private const string PARAM_GUEST_TOKEN = "GuestToken";

	// Token: 0x04003618 RID: 13848
	private const string PARAM_LINK_SOURCE = "LinkSource";

	// Token: 0x04003619 RID: 13849
	private const string PARAM_ACCEPTED_TERMS = "AcceptedTerms";

	// Token: 0x0400361A RID: 13850
	private string _guestToken;

	// Token: 0x0400361B RID: 13851
	private string _linkSource;

	// Token: 0x0400361C RID: 13852
	private int _hasAcceptedTerms;
}
