using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;

// Token: 0x02000399 RID: 921
public class ResponseLiveEventData : Response
{
	// Token: 0x040017F5 RID: 6133
	public LiveEventSchema Schema;

	// Token: 0x040017F6 RID: 6134
	public Dictionary<int, LiveEvent> LiveEvents = new Dictionary<int, LiveEvent>();
}
