using System;
using System.Linq;
using UnityEngine;

// Token: 0x020006A7 RID: 1703
public class UIMergeListItem : MonoBehaviour
{
	// Token: 0x06002FCC RID: 12236 RVA: 0x001475B8 File Offset: 0x001457B8
	public void Init(UIMergeDetail detail, MergeItem item)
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
		if (this.SpriteForeground != null)
		{
			this.SpriteForeground.gameObject.SetActive(!string.IsNullOrEmpty(item.IconFg));
			this.SpriteForeground.spriteName = item.IconFg;
		}
		base.gameObject.SetActive(true);
		this.onHandQty = 0;
		this.goalQty = item.Qty;
		InventoryItem[] array = (from x in Session.MyPlayerData.items
		where x.ID == item.ItemID
		select x).ToArray<InventoryItem>();
		if (array != null && array.Length != 0)
		{
			this.onHandQty = array.Sum((InventoryItem x) => x.Qty);
			if (this.onHandQty >= this.goalQty)
			{
				this.labelQty.color = InterfaceColors.Stats.Green;
			}
			else
			{
				this.labelQty.color = InterfaceColors.Stats.Red;
			}
		}
		this.labelQty.text = this.onHandQty.ToString() + " / " + this.goalQty.ToString();
	}

	// Token: 0x170004D4 RID: 1236
	// (get) Token: 0x06002FCD RID: 12237 RVA: 0x00147761 File Offset: 0x00145961
	public bool CheckQuantity
	{
		get
		{
			return this.onHandQty >= this.goalQty;
		}
	}

	// Token: 0x06002FCE RID: 12238 RVA: 0x00147774 File Offset: 0x00145974
	public void OnTooltip(bool show)
	{
		if (this.item != null)
		{
			if (show)
			{
				Tooltip.ShowAtMousePosition(this.item.GetToolTip(false), UIWidget.Pivot.BottomRight, null);
				return;
			}
			Tooltip.Hide();
		}
	}

	// Token: 0x04002DEA RID: 11754
	public UILabel labelName;

	// Token: 0x04002DEB RID: 11755
	public UILabel labelQty;

	// Token: 0x04002DEC RID: 11756
	public UISprite sprite;

	// Token: 0x04002DED RID: 11757
	public UISprite SpriteForeground;

	// Token: 0x04002DEE RID: 11758
	public int onHandQty;

	// Token: 0x04002DEF RID: 11759
	public int goalQty = 1;

	// Token: 0x04002DF0 RID: 11760
	private MergeItem item;
}
