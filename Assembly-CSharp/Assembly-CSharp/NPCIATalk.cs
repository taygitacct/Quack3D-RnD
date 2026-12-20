using System;

// Token: 0x020001BB RID: 443
public class NPCIATalk : NPCIA
{
	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000779 RID: 1913 RVA: 0x0002586D File Offset: 0x00023A6D
	public override string Icon
	{
		get
		{
			if (!string.IsNullOrEmpty(this.icon))
			{
				return this.icon;
			}
			return "Icon-Chat";
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x0600077A RID: 1914 RVA: 0x00025888 File Offset: 0x00023A88
	public override ApopState ApopState
	{
		get
		{
			ApopState apopState = ApopState.Talk;
			foreach (NPCIA npcia in this.children)
			{
				ApopState apopState2 = npcia.ApopState;
				if (this.IsAvailable())
				{
					if (apopState2 > apopState)
					{
						apopState = apopState2;
					}
				}
				else if (this.DontHideWhenLocked)
				{
					if (apopState2 == ApopState.QuestAvailable)
					{
						apopState2 = ApopState.LockedQuestAvailable;
					}
					else if (apopState2 == ApopState.QuestTurnin)
					{
						apopState2 = ApopState.LockedQuestTurnin;
					}
					else if (apopState2 == ApopState.QuestObjective)
					{
						apopState2 = ApopState.LockedQuestObjective;
					}
					if (apopState2 > apopState)
					{
						apopState = apopState2;
					}
				}
			}
			return apopState;
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x0600077B RID: 1915 RVA: 0x00025910 File Offset: 0x00023B10
	public override Quest TurnInQuest
	{
		get
		{
			foreach (NPCIA npcia in this.children)
			{
				if (npcia.TurnInQuest != null)
				{
					return npcia.TurnInQuest;
				}
			}
			return null;
		}
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x00025970 File Offset: 0x00023B70
	protected override void Init()
	{
		base.Init();
	}

	// Token: 0x0400064D RID: 1613
	public string Text;

	// Token: 0x0400064E RID: 1614
	public string icon;
}
