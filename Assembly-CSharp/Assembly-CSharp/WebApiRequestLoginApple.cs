using System;
using UnityEngine;

// Token: 0x02000794 RID: 1940
public class WebApiRequestLoginApple : WebApiRequestLogin
{
	// Token: 0x060037DE RID: 14302 RVA: 0x001846AF File Offset: 0x001828AF
	public WebApiRequestLoginApple(string idToken, string linkSource, int acceptedTerms = 0)
	{
		this._idToken = idToken;
		this._linkSource = linkSource;
		this._hasAcceptedTerms = acceptedTerms;
	}

	// Token: 0x060037DF RID: 14303 RVA: 0x001846CC File Offset: 0x001828CC
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwformWithStandardParams = base.GetWWWFormWithStandardParams();
		wwwformWithStandardParams.AddField("IdToken", this._idToken);
		wwwformWithStandardParams.AddField("LinkSource", this._linkSource);
		wwwformWithStandardParams.AddField("AcceptedTerms", this._hasAcceptedTerms);
		return wwwformWithStandardParams;
	}

	// Token: 0x040035FF RID: 13823
	private const string PARAM_ID_TOKEN = "IdToken";

	// Token: 0x04003600 RID: 13824
	private const string PARAM_LINK_SOURCE = "LinkSource";

	// Token: 0x04003601 RID: 13825
	private const string PARAM_ACCEPTED_TERMS = "AcceptedTerms";

	// Token: 0x04003602 RID: 13826
	private string _idToken;

	// Token: 0x04003603 RID: 13827
	private string _linkSource;

	// Token: 0x04003604 RID: 13828
	private int _hasAcceptedTerms;
}
