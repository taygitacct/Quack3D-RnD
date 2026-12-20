using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003A0 RID: 928
public static class LiveEventColorSwap
{
	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x000BD9B8 File Offset: 0x000BBBB8
	public static int SchemaID
	{
		get
		{
			return 11;
		}
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x000BD9BC File Offset: 0x000BBBBC
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		string string2 = liveEvent.GetString(schema, commandIndex, 1);
		int num = liveEvent.CommandTimes[commandIndex];
		if ((int)(DateTime.UtcNow - player.GetStartTime()).TotalMilliseconds > num + 2000)
		{
			return;
		}
		List<LiveEventColor> list = Game.Instance.LiveEventColors[@string];
		LiveEventColor liveEventColor = list[0];
		List<LiveEventColor> list2 = Game.Instance.LiveEventColors[string2];
		LiveEventColor liveEventColor2 = list2[0];
		Color color = liveEventColor.GetColor();
		Color color2 = liveEventColor2.GetColor();
		foreach (LiveEventColor liveEventColor3 in list2)
		{
			liveEventColor3.SetColor(color);
		}
		foreach (LiveEventColor liveEventColor4 in list)
		{
			liveEventColor4.SetColor(color2);
		}
	}
}
