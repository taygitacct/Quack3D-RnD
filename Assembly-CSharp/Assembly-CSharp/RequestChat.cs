using System;

// Token: 0x0200041C RID: 1052
public class RequestChat : Request
{
	// Token: 0x0600208E RID: 8334 RVA: 0x000C901C File Offset: 0x000C721C
	public RequestChat()
	{
		this.type = 4;
	}

	// Token: 0x0600208F RID: 8335 RVA: 0x000C902B File Offset: 0x000C722B
	public RequestChat(string r, string m)
	{
		this.recipient = r;
		this.msg = m;
		this.type = 4;
	}

	// Token: 0x06002090 RID: 8336 RVA: 0x000C9048 File Offset: 0x000C7248
	public void SetPublicMessage(int channelID, string msg)
	{
		this.cmd = 1;
		this.channelID = channelID;
		this.msg = msg;
	}

	// Token: 0x06002091 RID: 8337 RVA: 0x000C905F File Offset: 0x000C725F
	public void SetWhisper(string recipient, string msg)
	{
		this.cmd = 2;
		this.recipient = recipient;
		this.msg = msg;
	}

	// Token: 0x04001AF4 RID: 6900
	public string msg;

	// Token: 0x04001AF5 RID: 6901
	public int channelID;

	// Token: 0x04001AF6 RID: 6902
	public string recipient;

	// Token: 0x04001AF7 RID: 6903
	public int guildID;

	// Token: 0x04001AF8 RID: 6904
	public string sender;
}
