using System;
using UnityEngine;

// Token: 0x020005E9 RID: 1513
public class ChestButton : MonoBehaviour
{
	// Token: 0x060025D4 RID: 9684 RVA: 0x000DD2D7 File Offset: 0x000DB4D7
	public void Selected(bool isSelected)
	{
		this.Highlight.SetActive(isSelected);
	}

	// Token: 0x060025D5 RID: 9685 RVA: 0x000DD2E5 File Offset: 0x000DB4E5
	public void SetQty(int qty)
	{
		this.Qty = qty;
		this.ChestQty.text = this.Qty.ToString();
	}

	// Token: 0x060025D6 RID: 9686 RVA: 0x000DD304 File Offset: 0x000DB504
	public void Init(Item item)
	{
		this.ItemChest = item;
		this.ChestName.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name.ToUpper(),
			"[-]"
		});
		this.ChestSprite.spriteName = item.ChestSprite;
	}

	// Token: 0x040023AD RID: 9133
	public UILabel ChestName;

	// Token: 0x040023AE RID: 9134
	public UISprite ChestSprite;

	// Token: 0x040023AF RID: 9135
	public UILabel ChestQty;

	// Token: 0x040023B0 RID: 9136
	public GameObject Highlight;

	// Token: 0x040023B1 RID: 9137
	public Item ItemChest;

	// Token: 0x040023B2 RID: 9138
	public int Qty;
}
