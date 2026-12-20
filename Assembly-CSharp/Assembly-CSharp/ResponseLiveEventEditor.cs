using System;
using System.Collections.Generic;
using StatCurves.LiveEvents;

// Token: 0x0200039A RID: 922
public class ResponseLiveEventEditor : Response
{
	// Token: 0x040017F7 RID: 6135
	public LiveEventSchema Schema;

	// Token: 0x040017F8 RID: 6136
	public Dictionary<int, LiveEvent> EditorEvents = new Dictionary<int, LiveEvent>();
}
