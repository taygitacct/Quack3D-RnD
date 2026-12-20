using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000773 RID: 1907
public class UIPvpMatchStat : MonoBehaviour
{
	// Token: 0x06003749 RID: 14153 RVA: 0x0018253D File Offset: 0x0018073D
	public void Init(List<int> stats)
	{
		if (!this.resourcesLoaded)
		{
			this.LoadResources();
		}
		this.grid.AddStats(this.statType, stats);
	}

	// Token: 0x0600374A RID: 14154 RVA: 0x0018255F File Offset: 0x0018075F
	public void OnTooltip(bool show)
	{
		if (this.toolTip == null)
		{
			this.LoadResources();
		}
		if (show)
		{
			this.toolTip.Show();
			return;
		}
		this.toolTip.Hide();
	}

	// Token: 0x0600374B RID: 14155 RVA: 0x00182590 File Offset: 0x00180790
	private void LoadResources()
	{
		this.toolTipPrefab = (UnityEngine.Object.Instantiate(Resources.Load("UIElements/Pvp/ToolTips/" + this.ToolTipPrefabPaths[this.statType]), base.transform) as GameObject);
		this.toolTip = this.toolTipPrefab.GetComponent<UIPvpMatchToolTip>();
		this.resourcesLoaded = true;
	}

	// Token: 0x0400353F RID: 13631
	private readonly Dictionary<PvpMatchStatType, string> ToolTipPrefabPaths = new Dictionary<PvpMatchStatType, string>
	{
		{
			PvpMatchStatType.Kills,
			"UIPvpMatchToolTip_Kills"
		},
		{
			PvpMatchStatType.Deaths,
			"UIPvpMatchToolTip_Deaths"
		},
		{
			PvpMatchStatType.Assists,
			"UIPvpMatchToolTip_Assists"
		},
		{
			PvpMatchStatType.CombatDamage,
			"UIPvpMatchToolTip_CombatDamage"
		},
		{
			PvpMatchStatType.HealingDone,
			"UIPvpMatchToolTip_HealingDone"
		},
		{
			PvpMatchStatType.PointsCaptured,
			"UIPvpMatchToolTip_PointsCaptured"
		},
		{
			PvpMatchStatType.Wins,
			"UIPvpMatchToolTip_Wins"
		},
		{
			PvpMatchStatType.Losses,
			"UIPvpMatchToolTip_Losses"
		},
		{
			PvpMatchStatType.GloryRank,
			"UIPvpMatchToolTip_GloryRank"
		}
	};

	// Token: 0x04003540 RID: 13632
	[SerializeField]
	private PvpMatchStatType statType;

	// Token: 0x04003541 RID: 13633
	[SerializeField]
	private UIPvpMatchStatGrid grid;

	// Token: 0x04003542 RID: 13634
	private bool resourcesLoaded;

	// Token: 0x04003543 RID: 13635
	private UIPvpMatchToolTip toolTip;

	// Token: 0x04003544 RID: 13636
	private GameObject toolTipPrefab;
}
