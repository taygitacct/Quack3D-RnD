using System;
using UnityEngine;

// Token: 0x02000798 RID: 1944
public class WebApiRequestUserDelete : WebApiRequest
{
	// Token: 0x060037E6 RID: 14310 RVA: 0x001848A3 File Offset: 0x00182AA3
	public WebApiRequestUserDelete(int uid, string token)
	{
		this.uid = uid;
		this.token = token;
	}

	// Token: 0x060037E7 RID: 14311 RVA: 0x001848B9 File Offset: 0x00182AB9
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("uid", this.uid);
		wwwform.AddField("strToken", this.token);
		return wwwform;
	}

	// Token: 0x04003621 RID: 13857
	private const string PARAM_UID = "uid";

	// Token: 0x04003622 RID: 13858
	private const string PARAM_TOKEN = "strToken";

	// Token: 0x04003623 RID: 13859
	private int uid;

	// Token: 0x04003624 RID: 13860
	private string token;
}
