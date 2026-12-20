using System;
using UnityEngine;

// Token: 0x0200068F RID: 1679
public class UIItemCategory : MonoBehaviour
{
	// Token: 0x06002E04 RID: 11780 RVA: 0x00124E9C File Offset: 0x0012309C
	public void Init(UIInventory.FilterType category, int quantity)
	{
		if (quantity == 0)
		{
			this.CategoryLabel.color = new Color(1f, 1f, 1f, 0.2f);
			this.QuantityLabel.color = new Color(1f, 1f, 1f, 0.2f);
			this.CategoryIcon.color = new Color(1f, 1f, 1f, 0.2f);
		}
		this.Category = category;
		this.CategoryLabel.text = UIInventory.FilterLabels[this.Category];
		this.QuantityLabel.text = quantity.ToString();
	}

	// Token: 0x06002E05 RID: 11781 RVA: 0x00124F4C File Offset: 0x0012314C
	private void OnItemUpdate(UIInventory.FilterType item, int quantity)
	{
		this.Init(item, quantity);
	}

	// Token: 0x04002BF0 RID: 11248
	public UISprite CategoryIcon;

	// Token: 0x04002BF1 RID: 11249
	public UILabel CategoryLabel;

	// Token: 0x04002BF2 RID: 11250
	public UILabel QuantityLabel;

	// Token: 0x04002BF3 RID: 11251
	public UIInventory.FilterType Category;
}
