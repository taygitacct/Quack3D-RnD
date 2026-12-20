using System;
using System.Collections;
using System.Collections.Generic;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x0200039E RID: 926
public static class LiveEventColorChange
{
	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x000BD75A File Offset: 0x000BB95A
	public static int SchemaID
	{
		get
		{
			return 7;
		}
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x000BD75D File Offset: 0x000BB95D
	private static IEnumerator FadeToColor(LiveEventColor liveEventColor, Color startColor, Color endColor, float duration)
	{
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / duration;
			Color color = Color.Lerp(startColor, endColor, t);
			liveEventColor.SetColor(color);
			yield return null;
		}
		liveEventColor.SetColor(endColor);
		yield break;
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x000BD784 File Offset: 0x000BB984
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		List<LiveEventColor> list;
		if (!Game.Instance.LiveEventColors.TryGetValue(@string, out list))
		{
			return;
		}
		float @float = liveEvent.GetFloat(schema, commandIndex, 0);
		int @int = liveEvent.GetInt(schema, commandIndex, 0);
		int int2 = liveEvent.GetInt(schema, commandIndex, 1);
		int int3 = liveEvent.GetInt(schema, commandIndex, 2);
		int int4 = liveEvent.GetInt(schema, commandIndex, 3);
		Color color = new Color((float)@int / 255f, (float)int2 / 255f, (float)int3 / 255f, (float)int4 / 255f);
		int num = liveEvent.CommandTimes[commandIndex];
		DateTime d = player.GetStartTime().AddMilliseconds((double)num);
		double totalSeconds = (GameTime.ServerTime - d).TotalSeconds;
		if (totalSeconds > 2.0)
		{
			return;
		}
		bool flag = false;
		if (@float >= 0.01f)
		{
			flag = (totalSeconds <= (double)@float);
		}
		foreach (LiveEventColor liveEventColor in list)
		{
			if (liveEventColor.Coroutine != null)
			{
				liveEventColor.StopCoroutine(liveEventColor.Coroutine);
				liveEventColor.Coroutine = null;
			}
			if (flag)
			{
				Color color2 = liveEventColor.GetColor();
				liveEventColor.Coroutine = liveEventColor.StartCoroutine(LiveEventColorChange.FadeToColor(liveEventColor, color2, color, @float));
			}
			else
			{
				liveEventColor.SetColor(color);
			}
		}
	}
}
