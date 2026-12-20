using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200077B RID: 1915
public class UIPvpMatchToolTip : MonoBehaviour
{
	// Token: 0x0600376E RID: 14190 RVA: 0x00182D38 File Offset: 0x00180F38
	public void Awake()
	{
		this.label.text = this.ToolTips[this.toolTipType];
		this.label.transform.localPosition = new Vector3(6f, 6f, 0f);
		this.sprite.SetDimensions((int)this.label.localSize.x + 12, (int)this.label.localSize.y + 12);
		this.root.SetActive(false);
	}

	// Token: 0x0600376F RID: 14191 RVA: 0x00182DC4 File Offset: 0x00180FC4
	public void Show()
	{
		this.root.SetActive(true);
	}

	// Token: 0x06003770 RID: 14192 RVA: 0x00182DD2 File Offset: 0x00180FD2
	public void Hide()
	{
		this.root.SetActive(false);
	}

	// Token: 0x04003576 RID: 13686
	public const string ToolTipsPath = "UIElements/Pvp/ToolTips/";

	// Token: 0x04003577 RID: 13687
	private const int LabelOffsetXY = 6;

	// Token: 0x04003578 RID: 13688
	private readonly Dictionary<PvpMatchToolTipType, string> ToolTips = new Dictionary<PvpMatchToolTipType, string>
	{
		{
			PvpMatchToolTipType.Gold,
			"Gold"
		},
		{
			PvpMatchToolTipType.MarkOfGlory,
			"Marks of Glory"
		},
		{
			PvpMatchToolTipType.XP,
			"Character XP"
		},
		{
			PvpMatchToolTipType.ClassXP,
			"Class XP"
		},
		{
			PvpMatchToolTipType.Glory,
			"Class Glory"
		},
		{
			PvpMatchToolTipType.Kills,
			"Kills"
		},
		{
			PvpMatchToolTipType.Deaths,
			"Deaths"
		},
		{
			PvpMatchToolTipType.Assists,
			"Assists"
		},
		{
			PvpMatchToolTipType.CombatDamage,
			"Damage Dealt"
		},
		{
			PvpMatchToolTipType.HealingDone,
			"Healing Done"
		},
		{
			PvpMatchToolTipType.PointsCaptured,
			"Zones Captured"
		},
		{
			PvpMatchToolTipType.Wins,
			"Wins"
		},
		{
			PvpMatchToolTipType.Losses,
			"Matches Played"
		},
		{
			PvpMatchToolTipType.GloryRank,
			"Total Glory Level"
		}
	};

	// Token: 0x04003579 RID: 13689
	[SerializeField]
	private PvpMatchToolTipType toolTipType;

	// Token: 0x0400357A RID: 13690
	[SerializeField]
	private GameObject root;

	// Token: 0x0400357B RID: 13691
	[SerializeField]
	private UISprite sprite;

	// Token: 0x0400357C RID: 13692
	[SerializeField]
	private UILabel label;
}
