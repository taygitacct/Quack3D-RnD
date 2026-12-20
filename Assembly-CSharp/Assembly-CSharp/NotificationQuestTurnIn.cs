using System;

// Token: 0x02000607 RID: 1543
public class NotificationQuestTurnIn : NotificationQuest
{
	// Token: 0x06002703 RID: 9987 RVA: 0x000E6316 File Offset: 0x000E4516
	public void Init(Quest quest)
	{
		this.labelName.text = quest.Name;
	}

	// Token: 0x040024E7 RID: 9447
	public UILabel labelName;
}
