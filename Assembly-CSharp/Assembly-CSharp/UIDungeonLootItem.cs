using System;
using UnityEngine;

// Token: 0x02000749 RID: 1865
public class UIDungeonLootItem : MonoBehaviour
{
	// Token: 0x060035A5 RID: 13733 RVA: 0x0017853C File Offset: 0x0017673C
	public void Init(Item item)
	{
		this.item = item;
		this.labelName.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		this.sprite.spriteName = item.Icon;
		base.gameObject.SetActive(true);
	}

	// Token: 0x060035A6 RID: 13734 RVA: 0x001785B0 File Offset: 0x001767B0
	public void OnTooltip(bool show)
	{
		if (show)
		{
			Tooltip.ShowAtMousePosition(this.item.GetToolTip(true), UIWidget.Pivot.BottomRight, null);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x04003381 RID: 13185
	public UILabel labelName;

	// Token: 0x04003382 RID: 13186
	public UISprite sprite;

	// Token: 0x04003383 RID: 13187
	private Item item;
}
