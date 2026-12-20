using System;

// Token: 0x0200005C RID: 92
public class GlobalApiResponseGetClientPlatformVersion : GlobalApiResponse
{
	// Token: 0x040001BA RID: 442
	public static int Error_ClientIdNotFound = 2;

	// Token: 0x040001BB RID: 443
	public ClientVersionRecord clientVersion;

	// Token: 0x040001BC RID: 444
	public string minRequiredVersion;
}
