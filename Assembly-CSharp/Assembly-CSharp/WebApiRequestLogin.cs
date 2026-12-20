using System;
using UnityEngine;

// Token: 0x02000792 RID: 1938
public abstract class WebApiRequestLogin : WebApiRequest
{
	// Token: 0x060037DA RID: 14298 RVA: 0x00184626 File Offset: 0x00182826
	protected WWWForm GetWWWFormWithStandardParams()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("ClientID", Main.ClientID);
		wwwform.AddField("DeviceID", SystemInfo.deviceUniqueIdentifier);
		wwwform.AddField("BuildPlatform", (int)BuildPlatform.Get);
		return wwwform;
	}

	// Token: 0x040035F8 RID: 13816
	private const string PARAM_CLIENT_ID = "ClientID";

	// Token: 0x040035F9 RID: 13817
	private const string PARAM_DEVICE_UNIQUE_IDENTIFIER = "DeviceID";

	// Token: 0x040035FA RID: 13818
	private const string PARAM_BUILD_PLATFORM = "BuildPlatform";
}
