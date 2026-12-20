using System;
using StatCurves.LiveEvents;

// Token: 0x020003A3 RID: 931
public static class LiveEventNotifyHandler
{
	// Token: 0x170003FF RID: 1023
	// (get) Token: 0x06001ECC RID: 7884 RVA: 0x000BDDF5 File Offset: 0x000BBFF5
	public static int SchemaID
	{
		get
		{
			return 2;
		}
	}

	// Token: 0x06001ECD RID: 7885 RVA: 0x000BDDF8 File Offset: 0x000BBFF8
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		string @string = liveEvent.GetString(schema, commandIndex, 0);
		int num = liveEvent.CommandTimes[commandIndex];
		if ((int)(DateTime.UtcNow - player.GetStartTime()).TotalMilliseconds > num + 2000)
		{
			return;
		}
		Notification.ShowText(@string, 3f);
		Chat.Notify(@string, "[FFB71C]", Chat.FilterType.Notification);
	}
}
