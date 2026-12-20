using System;

// Token: 0x02000394 RID: 916
public class RequestLiveEventAddUpdate : Request
{
	// Token: 0x06001EB6 RID: 7862 RVA: 0x000BD62D File Offset: 0x000BB82D
	public RequestLiveEventAddUpdate(int liveEventID, string title, string description)
	{
		this.type = 54;
		this.cmd = 3;
		this.LiveEventID = liveEventID;
		this.Title = title;
		this.Description = description;
	}

	// Token: 0x040017E6 RID: 6118
	public int LiveEventID;

	// Token: 0x040017E7 RID: 6119
	public string Title;

	// Token: 0x040017E8 RID: 6120
	public string Description;
}
