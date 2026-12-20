using System;
using UnityEngine;

// Token: 0x02000660 RID: 1632
public class UICustomActionListItem : UIItem
{
	// Token: 0x06002A88 RID: 10888 RVA: 0x000F9780 File Offset: 0x000F7980
	public void SetSpellInfo(SpellTemplate spellT, Transform toolTipPosition)
	{
		this.toolTipPosition = toolTipPosition;
		this.item = spellT;
		this.Item = null;
		this.lblName.text = "[000000]" + spellT.name + "[-]";
		this.Icon.spriteName = spellT.icon;
		if (spellT.isPvpAction)
		{
			this.lblInfo.text = "[333333]PvP Skill[-]";
			return;
		}
		if (spellT.isBaseAction)
		{
			this.lblInfo.text = "[333333]Base Skill[-]";
			return;
		}
		if (spellT.heroicSkillBadgeID > 0)
		{
			this.lblInfo.text = "[333333]Heroic Skill[-]";
			return;
		}
		this.lblInfo.text = "[333333]" + Session.MyPlayerData.GetClassBySpellID(spellT.ID).Name + "[-]";
	}

	// Token: 0x06002A89 RID: 10889 RVA: 0x000F9850 File Offset: 0x000F7A50
	public void SetItemInfo(InventoryItem item, Transform ToolTipPosition)
	{
		this.toolTipPosition = ToolTipPosition;
		this.item = item;
		this.Item = item;
		this.lblName.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		this.lblInfo.text = item.GetTagline(true);
		this.Icon.spriteName = item.Icon;
		if (item.MaxStack > 1 && item.Qty > 1)
		{
			UILabel uilabel = this.lblName;
			uilabel.text = uilabel.text + " [000000]x" + item.Qty.ToString() + "[-]";
		}
	}

	// Token: 0x06002A8A RID: 10890 RVA: 0x000F9912 File Offset: 0x000F7B12
	public override void OnTooltip(bool show)
	{
		if (this.item != null)
		{
			if (show)
			{
				Tooltip.ShowAtPosition(this.item.ToolTipText, UIGame.Instance.MouseToolTipPosition, UIWidget.Pivot.TopRight);
				return;
			}
			Tooltip.Hide();
		}
	}

	// Token: 0x04002851 RID: 10321
	public UILabel lblName;

	// Token: 0x04002852 RID: 10322
	public UILabel lblInfo;

	// Token: 0x04002853 RID: 10323
	public IUIItem item;

	// Token: 0x04002854 RID: 10324
	private Transform toolTipPosition;
}
