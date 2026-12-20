using System;

// Token: 0x02000496 RID: 1174
public class RequestTimedChoice : Request
{
	// Token: 0x06002126 RID: 8486 RVA: 0x000CA1D9 File Offset: 0x000C83D9
	public RequestTimedChoice()
	{
		this.type = 36;
		this.cmd = 2;
	}

	// Token: 0x06002127 RID: 8487 RVA: 0x000CA1F0 File Offset: 0x000C83F0
	public RequestTimedChoice(bool choice)
	{
		this.type = 36;
		this.cmd = 2;
		this.choice = choice;
	}

	// Token: 0x04001CA9 RID: 7337
	public bool choice;
}
