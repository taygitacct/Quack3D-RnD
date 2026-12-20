using System;

// Token: 0x02000397 RID: 919
public class RequestLiveEventPlay : Request
{
	// Token: 0x06001EB9 RID: 7865 RVA: 0x000BD6D9 File Offset: 0x000BB8D9
	public RequestLiveEventPlay(int liveEventID, int startingCommand)
	{
		this.type = 54;
		this.cmd = 4;
		this.LiveEventID = liveEventID;
		this.StartingCommand = startingCommand;
	}

	// Token: 0x040017F2 RID: 6130
	public int LiveEventID;

	// Token: 0x040017F3 RID: 6131
	public int StartingCommand;
}
