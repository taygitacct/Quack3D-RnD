using System;

// Token: 0x0200038C RID: 908
public static class SteamStore
{
	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000BCBA0 File Offset: 0x000BADA0
	public static string GetWEBAPIURL
	{
		get
		{
			return Main.WebServiceURL + "/steam/";
		}
	}

	// Token: 0x040017CA RID: 6090
	public const string WEBAPIPWD = "Art789369!";

	// Token: 0x040017CB RID: 6091
	public const string STARTNEWTXN = "StartNewTransaction?";

	// Token: 0x040017CC RID: 6092
	public const string AUTHORIZETXN = "OnAuthorized?";

	// Token: 0x040017CD RID: 6093
	public static InitTxnResponse NewTxnResponse = new InitTxnResponse();

	// Token: 0x040017CE RID: 6094
	public static FinalizeTxnResponse FinalTxnResponse = new FinalizeTxnResponse();
}
