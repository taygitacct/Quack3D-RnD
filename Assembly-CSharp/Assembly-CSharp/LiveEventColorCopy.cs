using System;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x0200039F RID: 927
public static class LiveEventColorCopy
{
	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x000BD8F8 File Offset: 0x000BBAF8
	public static int SchemaID
	{
		get
		{
			return 12;
		}
	}

	// Token: 0x06001EC4 RID: 7876 RVA: 0x000BD8FC File Offset: 0x000BBAFC
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		string string2 = liveEvent.GetString(schema, commandIndex, 1);
		int num = liveEvent.CommandTimes[commandIndex];
		if ((int)(DateTime.UtcNow - player.GetStartTime()).TotalMilliseconds > num + 2000)
		{
			return;
		}
		Color color = Game.Instance.LiveEventColors[@string][0].GetColor();
		foreach (LiveEventColor liveEventColor in Game.Instance.LiveEventColors[string2])
		{
			liveEventColor.SetColor(color);
		}
	}
}
