using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000776 RID: 1910
public class UIPvpMatchTeam : MonoBehaviour
{
	// Token: 0x06003756 RID: 14166 RVA: 0x00182894 File Offset: 0x00180A94
	public void Init(List<PvpPlayerStats> teamStats, int teamScore, bool isWinner)
	{
		this.score.Init(teamScore, isWinner);
		if (teamStats != null)
		{
			this.kills.Init((from x in teamStats
			select x.kills).ToList<int>());
			this.deaths.Init((from x in teamStats
			select x.deaths).ToList<int>());
			this.assists.Init((from x in teamStats
			select x.assists).ToList<int>());
			this.combatDamage.Init((from x in teamStats
			select Entities.Instance.me.CalculateDisplayHpDelta(x.damageDealt)).ToList<int>());
			this.healingDone.Init((from x in teamStats
			select Entities.Instance.me.CalculateDisplayHpDelta(x.healingDone)).ToList<int>());
			this.pointsCaptured.Init((from x in teamStats
			select x.objectivesTaken).ToList<int>());
			int i = 0;
			while (i < this.players.Count)
			{
				if (teamStats.ElementAtOrDefault(i) == null)
				{
					goto IL_19D;
				}
				Player playerById = Entities.Instance.GetPlayerById(teamStats[i].playerID);
				if (playerById == null)
				{
					goto IL_19D;
				}
				this.players[i].Init(playerById.name, playerById.ClassIcon, playerById.isMe);
				IL_1B9:
				i++;
				continue;
				IL_19D:
				this.players[i].Init("", "", false);
				goto IL_1B9;
			}
			return;
		}
		this.DisplayNoTeam();
	}

	// Token: 0x06003757 RID: 14167 RVA: 0x00182A73 File Offset: 0x00180C73
	public void Show()
	{
		this.score.Show();
	}

	// Token: 0x06003758 RID: 14168 RVA: 0x00182A80 File Offset: 0x00180C80
	public void Hide()
	{
		this.score.Hide();
	}

	// Token: 0x06003759 RID: 14169 RVA: 0x00182A90 File Offset: 0x00180C90
	private void DisplayNoTeam()
	{
		this.kills.Init(this.NoTeam);
		this.deaths.Init(this.NoTeam);
		this.assists.Init(this.NoTeam);
		this.combatDamage.Init(this.NoTeam);
		this.healingDone.Init(this.NoTeam);
		this.pointsCaptured.Init(this.NoTeam);
		for (int i = 0; i < this.players.Count; i++)
		{
			this.players[i].Init("", "", false);
		}
	}

	// Token: 0x0400354D RID: 13645
	private readonly List<int> NoTeam = new List<int>();

	// Token: 0x0400354E RID: 13646
	[SerializeField]
	private UIPvpMatchTeamScore score;

	// Token: 0x0400354F RID: 13647
	[SerializeField]
	private List<UIPvpMatchPlayer> players;

	// Token: 0x04003550 RID: 13648
	[SerializeField]
	private UIPvpMatchStat kills;

	// Token: 0x04003551 RID: 13649
	[SerializeField]
	private UIPvpMatchStat deaths;

	// Token: 0x04003552 RID: 13650
	[SerializeField]
	private UIPvpMatchStat assists;

	// Token: 0x04003553 RID: 13651
	[SerializeField]
	private UIPvpMatchStat combatDamage;

	// Token: 0x04003554 RID: 13652
	[SerializeField]
	private UIPvpMatchStat healingDone;

	// Token: 0x04003555 RID: 13653
	[SerializeField]
	private UIPvpMatchStat pointsCaptured;
}
