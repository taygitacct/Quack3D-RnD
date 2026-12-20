using System;

// Token: 0x02000583 RID: 1411
public class BuildPlatform
{
	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x06002271 RID: 8817 RVA: 0x000CD0B9 File Offset: 0x000CB2B9
	private static BuildPlatform.BuildPlatforms SteamPlatform
	{
		get
		{
			return BuildPlatform.BuildPlatforms.STEAM_PC;
		}
	}

	// Token: 0x17000427 RID: 1063
	// (get) Token: 0x06002272 RID: 8818 RVA: 0x000CD0BC File Offset: 0x000CB2BC
	private static BuildPlatform.BuildPlatforms StandalonePlatform
	{
		get
		{
			return BuildPlatform.BuildPlatforms.PC;
		}
	}

	// Token: 0x17000428 RID: 1064
	// (get) Token: 0x06002273 RID: 8819 RVA: 0x000CD0BF File Offset: 0x000CB2BF
	public static BuildPlatform.BuildPlatforms Get
	{
		get
		{
			return BuildPlatform.SteamPlatform;
		}
	}

	// Token: 0x02000B84 RID: 2948
	public enum BuildPlatforms
	{
		// Token: 0x0400479F RID: 18335
		UNKNOWN,
		// Token: 0x040047A0 RID: 18336
		IOS,
		// Token: 0x040047A1 RID: 18337
		ANDROID,
		// Token: 0x040047A2 RID: 18338
		STEAM_PC,
		// Token: 0x040047A3 RID: 18339
		STEAM_MAC,
		// Token: 0x040047A4 RID: 18340
		STEAM_LINUX,
		// Token: 0x040047A5 RID: 18341
		PC,
		// Token: 0x040047A6 RID: 18342
		MAC,
		// Token: 0x040047A7 RID: 18343
		LINUX,
		// Token: 0x040047A8 RID: 18344
		WEBGL,
		// Token: 0x040047A9 RID: 18345
		XBOX,
		// Token: 0x040047AA RID: 18346
		SONY,
		// Token: 0x040047AB RID: 18347
		EDITOR
	}
}
