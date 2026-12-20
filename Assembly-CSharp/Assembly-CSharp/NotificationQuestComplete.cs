using System;

// Token: 0x02000606 RID: 1542
public class NotificationQuestComplete : NotificationQuest
{
	// Token: 0x06002700 RID: 9984 RVA: 0x000E6294 File Offset: 0x000E4494
	public void Init(Quest quest)
	{
		this.labelName.text = quest.Name;
		this.labelGold.text = quest.GoldReward().ToString();
		this.labelXP.text = quest.XPReward().ToString();
	}

	// Token: 0x06002701 RID: 9985 RVA: 0x000E62E4 File Offset: 0x000E44E4
	public override void Activate()
	{
		base.Activate();
		if (!UIFade.Instance.IsFading && !DialogueSlotManager.Instance.Inprogress)
		{
			AudioManager.PlaySfx("sfx_engine_questcomplete");
		}
	}

	// Token: 0x040024E4 RID: 9444
	public UILabel labelName;

	// Token: 0x040024E5 RID: 9445
	public UILabel labelGold;

	// Token: 0x040024E6 RID: 9446
	public UILabel labelXP;
}
