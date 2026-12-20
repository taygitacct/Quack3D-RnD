using System;

// Token: 0x020004F4 RID: 1268
public class ResponseGuildInvite : Response
{
	// Token: 0x060021A2 RID: 8610 RVA: 0x000CB15C File Offset: 0x000C935C
	public ResponseGuildInvite()
	{
		this.type = 40;
		this.cmd = 4;
	}

	// Token: 0x060021A3 RID: 8611 RVA: 0x000CB173 File Offset: 0x000C9373
	public int GetID()
	{
		return this.LeaderID;
	}

	// Token: 0x060021A4 RID: 8612 RVA: 0x000CB17B File Offset: 0x000C937B
	public string GetMessage()
	{
		return this.Message;
	}

	// Token: 0x060021A5 RID: 8613 RVA: 0x000CB183 File Offset: 0x000C9383
	public string GetName()
	{
		return this.LeaderName;
	}

	// Token: 0x04001E14 RID: 7700
	public int LeaderID;

	// Token: 0x04001E15 RID: 7701
	public string Message;

	// Token: 0x04001E16 RID: 7702
	public string LeaderName;

	// Token: 0x04001E17 RID: 7703
	public int guildID;
}
