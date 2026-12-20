using System;

// Token: 0x020004A0 RID: 1184
public class RequestVoteKickChoice : Request
{
	// Token: 0x06002131 RID: 8497 RVA: 0x000CA410 File Offset: 0x000C8610
	public RequestVoteKickChoice()
	{
		this.type = 31;
		this.cmd = 9;
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x000CA428 File Offset: 0x000C8628
	public RequestVoteKickChoice(bool choice)
	{
		this.type = 31;
		this.cmd = 9;
		this.choice = choice;
	}

	// Token: 0x04001CCE RID: 7374
	public bool choice;
}
