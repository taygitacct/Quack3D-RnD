using System;
using UnityEngine;

// Token: 0x02000340 RID: 832
public static class ServerPositionDebug
{
	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x06001C5A RID: 7258 RVA: 0x000B0E50 File Offset: 0x000AF050
	public static bool Enabled
	{
		get
		{
			return ServerPositionDebug.instance != null;
		}
	}

	// Token: 0x06001C5B RID: 7259 RVA: 0x000B0E5D File Offset: 0x000AF05D
	public static bool Toggle()
	{
		ServerPositionDebug.SetEnabled(!ServerPositionDebug.Enabled);
		return ServerPositionDebug.Enabled;
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x000B0E74 File Offset: 0x000AF074
	public static void SetEnabled(bool enable)
	{
		if (enable == ServerPositionDebug.Enabled)
		{
			return;
		}
		if (enable)
		{
			ServerPositionDebug.instance = new GameObject("~ServerPositionDebug")
			{
				hideFlags = HideFlags.HideAndDontSave
			}.AddComponent<ServerPositionDebugRenderer>();
			return;
		}
		if (ServerPositionDebug.instance != null)
		{
			UnityEngine.Object.Destroy(ServerPositionDebug.instance.gameObject);
			ServerPositionDebug.instance = null;
			return;
		}
		ServerPositionDebug.instance = null;
	}

	// Token: 0x06001C5D RID: 7261 RVA: 0x000B0ED3 File Offset: 0x000AF0D3
	public static void ForceOff()
	{
		ServerPositionDebug.SetEnabled(false);
	}

	// Token: 0x06001C5E RID: 7262 RVA: 0x000B0EDC File Offset: 0x000AF0DC
	public static string MoveBehaviorName(int value)
	{
		switch (value)
		{
		case 0:
			return "Wander";
		case 1:
			return "Stationary";
		case 2:
			return "Static";
		case 3:
			return "Loop";
		case 4:
			return "Pingpong";
		case 5:
			return "OneWay";
		default:
			return "?" + value.ToString();
		}
	}

	// Token: 0x04001586 RID: 5510
	public const float Draw_Radius = 100f;

	// Token: 0x04001587 RID: 5511
	public const float Desync_Warn_Distance = 1.5f;

	// Token: 0x04001588 RID: 5512
	public static readonly Color Server_Color = new Color(0.15f, 1f, 0.75f, 1f);

	// Token: 0x04001589 RID: 5513
	public static readonly Color Desync_Color = new Color(1f, 0.25f, 0.2f, 1f);

	// Token: 0x0400158A RID: 5514
	public static readonly Color Link_Color = new Color(1f, 1f, 1f, 0.65f);

	// Token: 0x0400158B RID: 5515
	private static ServerPositionDebugRenderer instance;
}
