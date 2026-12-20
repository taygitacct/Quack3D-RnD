using System;

// Token: 0x02000532 RID: 1330
public class ResponseNotify : Response
{
	// Token: 0x060021F2 RID: 8690 RVA: 0x000CB93E File Offset: 0x000C9B3E
	public ResponseNotify(string message, GameNotificationType notificationType = GameNotificationType.Both)
	{
		this.type = 27;
		this.cmd = 1;
		this.Message = message;
		this.NotificationType = notificationType;
	}

	// Token: 0x04001EFB RID: 7931
	public string Message;

	// Token: 0x04001EFC RID: 7932
	public GameNotificationType NotificationType = GameNotificationType.Both;
}
