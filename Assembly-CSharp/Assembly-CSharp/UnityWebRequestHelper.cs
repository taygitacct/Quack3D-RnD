using System;
using UnityEngine.Networking;

// Token: 0x0200078C RID: 1932
public class UnityWebRequestHelper
{
	// Token: 0x060037CD RID: 14285 RVA: 0x001843C2 File Offset: 0x001825C2
	public static string AppendCloudFlareRay(UnityWebRequest w, string customContext)
	{
		return customContext + " CF-Ray: " + w.GetResponseHeader("CF-Ray");
	}

	// Token: 0x060037CE RID: 14286 RVA: 0x001843DA File Offset: 0x001825DA
	public static string GetCloudFlareRay(UnityWebRequest w)
	{
		return "CF-Ray: " + w.GetResponseHeader("CF-Ray");
	}
}
