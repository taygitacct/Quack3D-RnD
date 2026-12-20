using System;

// Token: 0x020001B8 RID: 440
public class NPCIAAction : NPCIA
{
	// Token: 0x1700005D RID: 93
	// (get) Token: 0x06000768 RID: 1896 RVA: 0x00025494 File Offset: 0x00023694
	public override string Icon
	{
		get
		{
			if (!string.IsNullOrEmpty(this.icon))
			{
				return this.icon;
			}
			return "";
		}
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x06000769 RID: 1897 RVA: 0x000254B0 File Offset: 0x000236B0
	public override ApopState ApopState
	{
		get
		{
			if (this.Action is CTAQuestLoadCore)
			{
				CTAQuestLoadCore ctaquestLoadCore = this.Action as CTAQuestLoadCore;
				foreach (int questID in ctaquestLoadCore.TurnInQuestIDs)
				{
					if (Session.MyPlayerData.IsQuestComplete(questID))
					{
						if (this.IsAvailable())
						{
							return ApopState.QuestTurnin;
						}
						if (this.DontHideWhenLocked)
						{
							return ApopState.LockedQuestTurnin;
						}
					}
				}
				foreach (int num in ctaquestLoadCore.AcceptQuestIDs)
				{
					if (!Session.MyPlayerData.HasQuest(num) && Session.MyPlayerData.IsQuestAcceptable(Quests.Get(num)))
					{
						if (this.IsAvailable())
						{
							return ApopState.QuestAvailable;
						}
						if (this.DontHideWhenLocked)
						{
							return ApopState.LockedQuestAvailable;
						}
					}
				}
				return ApopState.Talk;
			}
			return ApopState.Talk;
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x0600076A RID: 1898 RVA: 0x000255BC File Offset: 0x000237BC
	public override Quest TurnInQuest
	{
		get
		{
			if (this.Action is CTAQuestLoadCore)
			{
				foreach (int num in (this.Action as CTAQuestLoadCore).TurnInQuestIDs)
				{
					Quest result = Quests.Get(num);
					if (Session.MyPlayerData.IsQuestComplete(num))
					{
						return result;
					}
				}
			}
			return null;
		}
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x0002563C File Offset: 0x0002383C
	public override bool IsAvailable()
	{
		if (this.Action is CTAQuestLoadCore)
		{
			return base.IsAvailable() && ((CTAQuestLoadCore)this.Action).AreQuestAvailable();
		}
		return base.IsAvailable();
	}

	// Token: 0x0600076C RID: 1900 RVA: 0x0002566C File Offset: 0x0002386C
	protected override void Init()
	{
		base.Init();
	}

	// Token: 0x04000649 RID: 1609
	public ClientTriggerActionCore Action;

	// Token: 0x0400064A RID: 1610
	public string icon;
}
