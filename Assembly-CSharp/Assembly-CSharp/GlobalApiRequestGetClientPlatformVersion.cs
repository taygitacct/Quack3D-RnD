using System;

// Token: 0x0200005A RID: 90
public class GlobalApiRequestGetClientPlatformVersion : GlobalApiRequest
{
	// Token: 0x06000241 RID: 577 RVA: 0x0000F649 File Offset: 0x0000D849
	public GlobalApiRequestGetClientPlatformVersion(int clientID)
	{
		this._clientID = clientID;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000F658 File Offset: 0x0000D858
	public override string GetURL()
	{
		return string.Concat(new string[]
		{
			Main.httpPrefix,
			"global.aq3d.com/api/Client/GetClientPlatformVersion2?ClientID=",
			this._clientID.ToString(),
			"&BuildPlatform=",
			((int)BuildPlatform.Get).ToString()
		});
	}

	// Token: 0x040001B6 RID: 438
	private int _clientID;
}
