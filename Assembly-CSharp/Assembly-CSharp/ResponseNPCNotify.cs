using System;

// Token: 0x0200052D RID: 1325
public class ResponseNPCNotify : Response
{
	// Token: 0x060021ED RID: 8685 RVA: 0x000CB8EA File Offset: 0x000C9AEA
	public ResponseNPCNotify(int spawnID, string message, GameNotificationType notificationType = GameNotificationType.Both)
	{
		this.type = 18;
		this.cmd = 10;
		this.spawnID = spawnID;
		this.message = message;
		this.NotificationType = notificationType;
	}

	// Token: 0x04001EEE RID: 7918
	public int spawnID;

	// Token: 0x04001EEF RID: 7919
	public string message;

	// Token: 0x04001EF0 RID: 7920
	public GameNotificationType NotificationType = GameNotificationType.Both;
}
