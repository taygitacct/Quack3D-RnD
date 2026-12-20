using System;

// Token: 0x020006FE RID: 1790
public class GameTime
{
	// Token: 0x06003411 RID: 13329 RVA: 0x0016D003 File Offset: 0x0016B203
	public static void Init(DateTime server, DateTime login)
	{
		GameTime.server = server;
		GameTime.login = login;
		GameTime.client = DateTime.UtcNow;
	}

	// Token: 0x17000505 RID: 1285
	// (get) Token: 0x06003412 RID: 13330 RVA: 0x0016D01C File Offset: 0x0016B21C
	public static float realtimeSinceServerStartup
	{
		get
		{
			return (float)((GameTime.login - GameTime.server).TotalSeconds + (DateTime.UtcNow - GameTime.client).TotalSeconds);
		}
	}

	// Token: 0x17000506 RID: 1286
	// (get) Token: 0x06003413 RID: 13331 RVA: 0x0016D05C File Offset: 0x0016B25C
	public static DateTime ServerTime
	{
		get
		{
			return GameTime.login.AddSeconds((DateTime.UtcNow - GameTime.client).TotalSeconds);
		}
	}

	// Token: 0x040031E1 RID: 12769
	private static DateTime login;

	// Token: 0x040031E2 RID: 12770
	private static DateTime server;

	// Token: 0x040031E3 RID: 12771
	private static DateTime client;
}
