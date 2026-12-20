using System;

// Token: 0x0200058E RID: 1422
public static class Platform
{
	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x06002314 RID: 8980 RVA: 0x000D066C File Offset: 0x000CE86C
	public static bool IsIOS
	{
		get
		{
			return Platform.isIOS;
		}
	}

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x06002315 RID: 8981 RVA: 0x000D0673 File Offset: 0x000CE873
	public static bool IsAndroid
	{
		get
		{
			return Platform.isAndroid;
		}
	}

	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x06002316 RID: 8982 RVA: 0x000D067A File Offset: 0x000CE87A
	public static bool IsMobile
	{
		get
		{
			return Platform.IsAndroid || Platform.IsIOS;
		}
	}

	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x06002317 RID: 8983 RVA: 0x000D068A File Offset: 0x000CE88A
	public static bool IsPC
	{
		get
		{
			return Platform.isPC;
		}
	}

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x06002318 RID: 8984 RVA: 0x000D0691 File Offset: 0x000CE891
	public static bool IsMac
	{
		get
		{
			return Platform.isMac;
		}
	}

	// Token: 0x17000433 RID: 1075
	// (get) Token: 0x06002319 RID: 8985 RVA: 0x000D0698 File Offset: 0x000CE898
	public static bool IsLinux
	{
		get
		{
			return Platform.isLinux;
		}
	}

	// Token: 0x17000434 RID: 1076
	// (get) Token: 0x0600231A RID: 8986 RVA: 0x000D069F File Offset: 0x000CE89F
	public static bool IsDesktop
	{
		get
		{
			return Platform.IsPC || Platform.IsMac || Platform.IsLinux;
		}
	}

	// Token: 0x17000435 RID: 1077
	// (get) Token: 0x0600231B RID: 8987 RVA: 0x000D06B6 File Offset: 0x000CE8B6
	public static bool IsWebGL
	{
		get
		{
			return Platform.isWebGL;
		}
	}

	// Token: 0x17000436 RID: 1078
	// (get) Token: 0x0600231C RID: 8988 RVA: 0x000D06BD File Offset: 0x000CE8BD
	public static bool IsEditor
	{
		get
		{
			return Platform.isEditor;
		}
	}

	// Token: 0x0600231D RID: 8989 RVA: 0x000D06C4 File Offset: 0x000CE8C4
	public static string GetPlatformName()
	{
		if (Platform.IsIOS)
		{
			return "iOS";
		}
		if (Platform.IsAndroid)
		{
			return "Android";
		}
		if (Platform.IsWebGL)
		{
			return "Web";
		}
		if (Platform.IsMac)
		{
			return "Mac";
		}
		if (Platform.IsPC)
		{
			return "Windows";
		}
		if (Platform.IsEditor)
		{
			return "Editor";
		}
		return "Unknown";
	}

	// Token: 0x04002059 RID: 8281
	private static bool isIOS = false;

	// Token: 0x0400205A RID: 8282
	private static bool isAndroid = false;

	// Token: 0x0400205B RID: 8283
	private static bool isPC = true;

	// Token: 0x0400205C RID: 8284
	private static bool isMac = false;

	// Token: 0x0400205D RID: 8285
	private static bool isLinux = false;

	// Token: 0x0400205E RID: 8286
	private static bool isWebGL = false;

	// Token: 0x0400205F RID: 8287
	private static bool isEditor = false;
}
