using System;

// Token: 0x02000460 RID: 1120
public class RequestMailSettingUpdate : Request
{
	// Token: 0x060020E9 RID: 8425 RVA: 0x000C9AF4 File Offset: 0x000C7CF4
	public RequestMailSettingUpdate()
	{
		this.type = 51;
		this.cmd = 8;
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x000C9B0B File Offset: 0x000C7D0B
	public RequestMailSettingUpdate(Player.MailSettingType mailSetting)
	{
		this.type = 51;
		this.cmd = 8;
		this.MailSetting = mailSetting;
	}

	// Token: 0x04001BA3 RID: 7075
	public Player.MailSettingType MailSetting;
}
