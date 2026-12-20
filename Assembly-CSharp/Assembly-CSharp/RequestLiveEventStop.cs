using System;

// Token: 0x02000398 RID: 920
public class RequestLiveEventStop : Request
{
	// Token: 0x06001EBA RID: 7866 RVA: 0x000BD6FE File Offset: 0x000BB8FE
	public RequestLiveEventStop(int liveEventID)
	{
		this.type = 54;
		this.cmd = 6;
		this.LiveEventID = liveEventID;
	}

	// Token: 0x040017F4 RID: 6132
	public int LiveEventID;
}
