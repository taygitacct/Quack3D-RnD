using System;

// Token: 0x0200054C RID: 1356
internal class ResponsePvpMatchEnd : Response
{
	// Token: 0x06002216 RID: 8726 RVA: 0x000CBC7F File Offset: 0x000C9E7F
	public ResponsePvpMatchEnd()
	{
		this.type = 20;
		this.cmd = 13;
	}

	// Token: 0x06002217 RID: 8727 RVA: 0x000CBC97 File Offset: 0x000C9E97
	public ResponsePvpMatchEnd(PvpMatchInfo matchInfo, PvpRewardInfo rewardInfo)
	{
		this.type = 20;
		this.cmd = 13;
		this.matchInfo = matchInfo;
		this.rewardInfo = rewardInfo;
	}

	// Token: 0x04001F35 RID: 7989
	public PvpMatchInfo matchInfo;

	// Token: 0x04001F36 RID: 7990
	public PvpRewardInfo rewardInfo;
}
