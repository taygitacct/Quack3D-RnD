using System;
using StatCurves.LiveEvents;

// Token: 0x020003A6 RID: 934
public static class LiveEventPlayLiveEventHandler
{
	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000BDF44 File Offset: 0x000BC144
	public static int SchemaID
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x000BDF48 File Offset: 0x000BC148
	public static void Handle(LiveEvent liveEvent, LiveEventSchema schema, LiveEventPlayer player, int commandIndex)
	{
		int num = liveEvent.CommandTimes[commandIndex];
		int @int = liveEvent.GetInt(schema, commandIndex, 0);
		LiveEventClientHandlerRegistry handlerRegistry = Session.MyPlayerData.HandlerRegistry;
		DateTime startTime = player.GetStartTime().AddMilliseconds((double)num);
		LiveEventClientPlayer liveEventClientPlayer = new LiveEventClientPlayer(Session.MyPlayerData.LiveEventsData.EditorLiveEvents[@int], schema, handlerRegistry, startTime);
		liveEventClientPlayer.Play(GameTime.ServerTime);
		player.AddSubEvent(liveEventClientPlayer);
	}
}
