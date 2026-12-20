using System;
using StatCurves.LiveEvents;

// Token: 0x0200039B RID: 923
public class ResponseLiveEventEditorAddUpdate : Response
{
	// Token: 0x040017F9 RID: 6137
	public int LiveEventID;

	// Token: 0x040017FA RID: 6138
	public int CommandID;

	// Token: 0x040017FB RID: 6139
	public LiveEvent EditorEvent;

	// Token: 0x040017FC RID: 6140
	public LiveEvent ClientEvent;
}
