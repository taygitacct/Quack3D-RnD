using System;

// Token: 0x02000521 RID: 1313
public class ResponseMailSettingUpdate : Response
{
	// Token: 0x060021DF RID: 8671 RVA: 0x000CB7ED File Offset: 0x000C99ED
	public ResponseMailSettingUpdate()
	{
		this.type = 51;
		this.cmd = 8;
	}

	// Token: 0x060021E0 RID: 8672 RVA: 0x000CB804 File Offset: 0x000C9A04
	public ResponseMailSettingUpdate(int entityID, Player.MailSettingType mailSetting)
	{
		this.type = 51;
		this.cmd = 8;
		this.EntityID = entityID;
		this.MailSetting = mailSetting;
	}

	// Token: 0x04001ECE RID: 7886
	public int EntityID;

	// Token: 0x04001ECF RID: 7887
	public Player.MailSettingType MailSetting;
}
