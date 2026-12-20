using System;

// Token: 0x02000605 RID: 1541
public class NotificationQuestAccept : NotificationQuest
{
	// Token: 0x060026FD RID: 9981 RVA: 0x000E624D File Offset: 0x000E444D
	public void Init(Quest quest)
	{
		this.labelName.text = quest.Name;
	}

	// Token: 0x060026FE RID: 9982 RVA: 0x000E6260 File Offset: 0x000E4460
	public override void Activate()
	{
		base.Activate();
		if (!UIFade.Instance.IsFading && !DialogueSlotManager.Instance.Inprogress)
		{
			AudioManager.PlaySfx("sfx_engine_questaccept");
		}
	}

	// Token: 0x040024E3 RID: 9443
	public UILabel labelName;
}
