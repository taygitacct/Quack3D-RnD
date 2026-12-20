using System;

// Token: 0x020004B0 RID: 1200
public class ResponseAreaMatchState : Response
{
	// Token: 0x06002146 RID: 8518 RVA: 0x000CA650 File Offset: 0x000C8850
	public ResponseAreaMatchState()
	{
		this.type = 7;
		this.cmd = 5;
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x000CA666 File Offset: 0x000C8866
	public ResponseAreaMatchState(MatchState state)
	{
		this.type = 7;
		this.cmd = 5;
		this.MatchState = state;
	}

	// Token: 0x04001CED RID: 7405
	public MatchState MatchState;
}
