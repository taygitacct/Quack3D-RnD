using System;

// Token: 0x02000578 RID: 1400
public class ResponseVoteKickStart : Response
{
	// Token: 0x0600224B RID: 8779 RVA: 0x000CC185 File Offset: 0x000CA385
	public ResponseVoteKickStart()
	{
		this.type = 31;
		this.cmd = 8;
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x000CC19C File Offset: 0x000CA39C
	public ResponseVoteKickStart(int playerID)
	{
		this.type = 31;
		this.cmd = 8;
		this.playerID = playerID;
	}

	// Token: 0x04001FA2 RID: 8098
	public int playerID;
}
