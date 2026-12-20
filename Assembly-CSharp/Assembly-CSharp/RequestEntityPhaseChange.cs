using System;

// Token: 0x02000434 RID: 1076
public class RequestEntityPhaseChange : Request
{
	// Token: 0x060020AC RID: 8364 RVA: 0x000C942E File Offset: 0x000C762E
	public RequestEntityPhaseChange()
	{
		this.type = 53;
	}

	// Token: 0x060020AD RID: 8365 RVA: 0x000C943E File Offset: 0x000C763E
	public RequestEntityPhaseChange(int newPhase)
	{
		this.type = 53;
		this.newPhase = newPhase;
	}

	// Token: 0x04001B58 RID: 7000
	public int newPhase;
}
