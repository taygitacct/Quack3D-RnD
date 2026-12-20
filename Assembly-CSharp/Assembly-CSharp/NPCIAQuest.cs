using System;
using System.Collections.Generic;

// Token: 0x020001B9 RID: 441
public class NPCIAQuest : NPCIA
{
	// Token: 0x17000060 RID: 96
	// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002567C File Offset: 0x0002387C
	public override string Icon
	{
		get
		{
			if (this.ApopState != ApopState.QuestTurnin)
			{
				return "Icon-Quest";
			}
			return "Icon-QuestTurnin";
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x0600076F RID: 1903 RVA: 0x00025692 File Offset: 0x00023892
	public override string CurrentLabel
	{
		get
		{
			if (this.ApopState != ApopState.QuestTurnin)
			{
				return "Quest";
			}
			return "Turn in Quest";
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000770 RID: 1904 RVA: 0x000256A8 File Offset: 0x000238A8
	public override ApopState ApopState
	{
		get
		{
			ApopState apopState = ApopState.Talk;
			foreach (int num in this.QuestIDs)
			{
				if (Session.MyPlayerData.IsQuestComplete(num))
				{
					if (this.IsAvailable())
					{
						if (ApopState.QuestTurnin > apopState)
						{
							apopState = ApopState.QuestTurnin;
						}
					}
					else if (this.DontHideWhenLocked && ApopState.LockedQuestTurnin > apopState)
					{
						apopState = ApopState.LockedQuestTurnin;
					}
				}
				else if (!Session.MyPlayerData.HasQuest(num) && Session.MyPlayerData.IsQuestAcceptable(Quests.Get(num)))
				{
					if (this.IsAvailable())
					{
						if (ApopState.QuestAvailable > apopState)
						{
							apopState = ApopState.QuestAvailable;
						}
					}
					else if (this.DontHideWhenLocked && ApopState.LockedQuestAvailable > apopState)
					{
						apopState = ApopState.LockedQuestAvailable;
					}
				}
			}
			return apopState;
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000771 RID: 1905 RVA: 0x00025764 File Offset: 0x00023964
	public override Quest TurnInQuest
	{
		get
		{
			foreach (int num in this.QuestIDs)
			{
				Quest result = Quests.Get(num);
				if (Session.MyPlayerData.IsQuestComplete(num))
				{
					return result;
				}
			}
			return null;
		}
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x000257CC File Offset: 0x000239CC
	public bool AreQuestAvailable()
	{
		foreach (int id in this.QuestIDs)
		{
			Quest quest = Quests.Get(id);
			if (quest == null || Session.MyPlayerData.IsQuestAcceptable(quest))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x00025834 File Offset: 0x00023A34
	public override bool IsAvailable()
	{
		return base.IsAvailable() && this.AreQuestAvailable();
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x00025846 File Offset: 0x00023A46
	protected override void Init()
	{
		base.Init();
	}

	// Token: 0x0400064B RID: 1611
	public List<int> QuestIDs;
}
