using System;
using UnityEngine;

// Token: 0x02000797 RID: 1943
public class WebApiRequestStopReconnect : WebApiRequest
{
	// Token: 0x060037E4 RID: 14308 RVA: 0x00184864 File Offset: 0x00182A64
	public WebApiRequestStopReconnect(int charID, string token)
	{
		this.charID = charID;
		this.token = token;
	}

	// Token: 0x060037E5 RID: 14309 RVA: 0x0018487A File Offset: 0x00182A7A
	public override WWWForm GetWWWForm()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("CharID", this.charID);
		wwwform.AddField("Token", this.token);
		return wwwform;
	}

	// Token: 0x0400361D RID: 13853
	private const string PARAM_CHARID = "CharID";

	// Token: 0x0400361E RID: 13854
	private const string PARAM_TOKEN = "Token";

	// Token: 0x0400361F RID: 13855
	public int charID;

	// Token: 0x04003620 RID: 13856
	public string token;
}
