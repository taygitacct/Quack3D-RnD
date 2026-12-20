using System;

// Token: 0x020006EB RID: 1771
public static class ArtixString
{
	// Token: 0x060033D6 RID: 13270 RVA: 0x0016B823 File Offset: 0x00169A23
	public static string AddCommas(int number)
	{
		return string.Format("{0:#,###0}", number);
	}

	// Token: 0x060033D7 RID: 13271 RVA: 0x0016B835 File Offset: 0x00169A35
	public static string AddCommas(float number)
	{
		return number.ToString("##,##0.##");
	}

	// Token: 0x060033D8 RID: 13272 RVA: 0x0016B843 File Offset: 0x00169A43
	public static string AddCommas(decimal number)
	{
		return number.ToString("##,##0.##");
	}

	// Token: 0x060033D9 RID: 13273 RVA: 0x0016B851 File Offset: 0x00169A51
	public static int[] ParseCommaDelimited(this string s)
	{
		return Array.ConvertAll<string, int>(s.Split(',', StringSplitOptions.None), new Converter<string, int>(int.Parse));
	}

	// Token: 0x060033DA RID: 13274 RVA: 0x0016B870 File Offset: 0x00169A70
	public static string FormatDuration(float seconds)
	{
		if (seconds == 0f)
		{
			return "Instant";
		}
		float num = Math.Abs(seconds - (float)((int)seconds));
		TimeSpan timeSpan = new TimeSpan(0, 0, (int)seconds);
		string text = "";
		if (timeSpan.Days > 0)
		{
			text = text + timeSpan.Days.ToString() + "d ";
		}
		if (timeSpan.Hours > 0)
		{
			text = text + timeSpan.Hours.ToString() + "h ";
		}
		if (timeSpan.Minutes > 0)
		{
			text = text + timeSpan.Minutes.ToString() + "m ";
		}
		if ((float)timeSpan.Seconds + num > 0f)
		{
			text += ((float)timeSpan.Seconds + num).ToString("0.##");
			text += "s";
		}
		return text;
	}

	// Token: 0x17000502 RID: 1282
	// (get) Token: 0x060033DB RID: 13275 RVA: 0x0016B953 File Offset: 0x00169B53
	public static string UpArrow
	{
		get
		{
			return "↑";
		}
	}

	// Token: 0x17000503 RID: 1283
	// (get) Token: 0x060033DC RID: 13276 RVA: 0x0016B95A File Offset: 0x00169B5A
	public static string DownArrow
	{
		get
		{
			return "↓";
		}
	}
}
