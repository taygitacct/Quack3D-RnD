using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000592 RID: 1426
public static class Session
{
	// Token: 0x140000A4 RID: 164
	// (add) Token: 0x0600232C RID: 9004 RVA: 0x000D09C0 File Offset: 0x000CEBC0
	// (remove) Token: 0x0600232D RID: 9005 RVA: 0x000D09F4 File Offset: 0x000CEBF4
	public static event Action<string> OnSessionDataUpdated;

	// Token: 0x0600232E RID: 9006 RVA: 0x000D0A27 File Offset: 0x000CEC27
	public static void Set(string key, float timeStamp)
	{
		if (!Session.SessionData.ContainsKey(key))
		{
			Session.SessionData.Add(key, timeStamp);
			if (Session.OnSessionDataUpdated != null)
			{
				Session.OnSessionDataUpdated(key);
			}
		}
	}

	// Token: 0x0600232F RID: 9007 RVA: 0x000D0A54 File Offset: 0x000CEC54
	public static bool Has(string key)
	{
		return Session.SessionData.ContainsKey(key);
	}

	// Token: 0x06002330 RID: 9008 RVA: 0x000D0A61 File Offset: 0x000CEC61
	public static float Get(string key)
	{
		if (Session.SessionData.ContainsKey(key))
		{
			return Session.SessionData[key];
		}
		throw new Exception("Key not found.");
	}

	// Token: 0x06002331 RID: 9009 RVA: 0x000D0A86 File Offset: 0x000CEC86
	public static void Clear(string key)
	{
		if (Session.SessionData.ContainsKey(key))
		{
			Session.SessionData.Remove(key);
		}
	}

	// Token: 0x06002332 RID: 9010 RVA: 0x000D0AA1 File Offset: 0x000CECA1
	public static void Clear()
	{
		Session.SessionData.Clear();
		Session.SummonWord = null;
		Session.AutoConnectServer = false;
	}

	// Token: 0x04002075 RID: 8309
	public static bool IsGuest;

	// Token: 0x04002076 RID: 8310
	public static bool IsReconnectable;

	// Token: 0x04002077 RID: 8311
	public static bool AppleUserHasAQ3DLogin;

	// Token: 0x04002078 RID: 8312
	public static Account Account;

	// Token: 0x04002079 RID: 8313
	public static MyPlayerData MyPlayerData;

	// Token: 0x0400207A RID: 8314
	public static HousingManager HousingManager;

	// Token: 0x0400207B RID: 8315
	private static Dictionary<string, float> SessionData = new Dictionary<string, float>();

	// Token: 0x0400207D RID: 8317
	public static string SummonWord;

	// Token: 0x0400207E RID: 8318
	public static GotoInfo pendingGoto;

	// Token: 0x0400207F RID: 8319
	public static ServerInfo pendingServer;

	// Token: 0x04002080 RID: 8320
	public static bool AutoConnectServer;

	// Token: 0x04002081 RID: 8321
	public static Stopwatch LoginStopwatch;

	// Token: 0x04002082 RID: 8322
	public static bool EditorShowMapMachineShapes = false;
}
