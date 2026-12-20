using System;

// Token: 0x020004B4 RID: 1204
public class ResponseBitFlagUpdate : Response
{
	// Token: 0x0600214B RID: 8523 RVA: 0x000CA6B7 File Offset: 0x000C88B7
	public ResponseBitFlagUpdate()
	{
		this.type = 17;
		this.cmd = 9;
	}

	// Token: 0x0600214C RID: 8524 RVA: 0x000CA6CF File Offset: 0x000C88CF
	public ResponseBitFlagUpdate(Badge badge, bool value, bool notify)
	{
		this.type = 17;
		this.cmd = 9;
		this.Badge = badge;
		this.Value = value;
		this.Notify = notify;
	}

	// Token: 0x04001CF7 RID: 7415
	public bool Value;

	// Token: 0x04001CF8 RID: 7416
	public Badge Badge;

	// Token: 0x04001CF9 RID: 7417
	public bool Notify;

	// Token: 0x04001CFA RID: 7418
	public bool ShowInChat;
}
