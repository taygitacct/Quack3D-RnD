using System;

// Token: 0x02000260 RID: 608
public static class LocalBundleOverride
{
	// Token: 0x06001038 RID: 4152 RVA: 0x0005EC24 File Offset: 0x0005CE24
	public static bool IsLocalUrl(string url)
	{
		return !string.IsNullOrEmpty(url) && url.StartsWith("file://", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06001039 RID: 4153 RVA: 0x0005EC3C File Offset: 0x0005CE3C
	public static bool Enabled
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x0005EC3F File Offset: 0x0005CE3F
	public static string ResolveUrl(string serverFileName)
	{
		return null;
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x0005EC42 File Offset: 0x0005CE42
	public static void LogStatus()
	{
	}

	// Token: 0x04000C03 RID: 3075
	public const string FileUrlPrefix = "file://";
}
