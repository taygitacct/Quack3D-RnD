using System;

// Token: 0x02000536 RID: 1334
public class ResponsePartyInvite : Response, IMessage
{
	// Token: 0x060021F7 RID: 8695 RVA: 0x000CB9ED File Offset: 0x000C9BED
	public ResponsePartyInvite()
	{
		this.type = 31;
		this.cmd = 1;
	}

	// Token: 0x060021F8 RID: 8696 RVA: 0x000CBA04 File Offset: 0x000C9C04
	public int GetID()
	{
		return this.LeaderID;
	}

	// Token: 0x060021F9 RID: 8697 RVA: 0x000CBA0C File Offset: 0x000C9C0C
	public string GetMessage()
	{
		return this.Message;
	}

	// Token: 0x060021FA RID: 8698 RVA: 0x000CBA14 File Offset: 0x000C9C14
	public string GetName()
	{
		return this.LeaderName;
	}

	// Token: 0x04001F02 RID: 7938
	public int LeaderID;

	// Token: 0x04001F03 RID: 7939
	public string Message;

	// Token: 0x04001F04 RID: 7940
	public string LeaderName;
}
