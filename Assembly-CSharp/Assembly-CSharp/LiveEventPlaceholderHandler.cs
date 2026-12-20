using System;
using StatCurves.LiveEvents;

// Token: 0x020003A4 RID: 932
public static class LiveEventPlaceholderHandler
{
	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x06001ECE RID: 7886 RVA: 0x000BDE52 File Offset: 0x000BC052
	public static int SchemaID
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x000BDE58 File Offset: 0x000BC058
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		int num = liveEvent.CommandTimes[commandIndex];
		if ((int)(DateTime.UtcNow - player.GetStartTime()).TotalMilliseconds > num + 2000)
		{
			return;
		}
		Notification.ShowText(@string, 3f);
	}
}
