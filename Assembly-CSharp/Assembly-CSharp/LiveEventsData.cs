using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;

// Token: 0x020003AB RID: 939
public class LiveEventsData
{
	// Token: 0x04001809 RID: 6153
	public LiveEventSchema Schema;

	// Token: 0x0400180A RID: 6154
	public Dictionary<int, LiveEvent> ClientLiveEvents = new Dictionary<int, LiveEvent>();

	// Token: 0x0400180B RID: 6155
	public Dictionary<int, LiveEvent> EditorLiveEvents = new Dictionary<int, LiveEvent>();

	// Token: 0x0400180C RID: 6156
	public Dictionary<int, LiveEventClientPlayer> LiveEventPlayers = new Dictionary<int, LiveEventClientPlayer>();
}
