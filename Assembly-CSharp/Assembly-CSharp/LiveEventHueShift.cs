using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003A1 RID: 929
public static class LiveEventHueShift
{
	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x000BDAC8 File Offset: 0x000BBCC8
	public static int SchemaID
	{
		get
		{
			return 9;
		}
	}

	// Token: 0x06001EC8 RID: 7880 RVA: 0x000BDACC File Offset: 0x000BBCCC
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		int num = liveEvent.CommandTimes[commandIndex];
		if ((int)(DateTime.UtcNow - player.GetStartTime()).TotalMilliseconds > num + 2000)
		{
			return;
		}
		List<LiveEventColor> list;
		if (Game.Instance.LiveEventColors.TryGetValue(@string, out list))
		{
			float @float = liveEvent.GetFloat(schema, commandIndex, 0);
			foreach (LiveEventColor liveEventColor in list)
			{
				float num2;
				float s;
				float v;
				Color.RGBToHSV(liveEventColor.GetColor(), out num2, out s, out v);
				Color color = Color.HSVToRGB((num2 + @float) % 1f, s, v);
				liveEventColor.SetColor(color);
			}
		}
	}
}
