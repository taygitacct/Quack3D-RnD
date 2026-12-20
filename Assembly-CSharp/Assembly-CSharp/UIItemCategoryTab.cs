using System;
using UnityEngine;

// Token: 0x02000690 RID: 1680
public class UIItemCategoryTab : MonoBehaviour
{
	// Token: 0x06002E07 RID: 11783 RVA: 0x00124F60 File Offset: 0x00123160
	public void Init(UIInventory.FilterType selectedCategory, UIInventory.FilterType category, int quantity)
	{
		this.ActiveSprite.gameObject.SetActive(selectedCategory == category);
		this.Category = category;
		bool flag = this.Category == UIInventory.FilterType.Pet || this.Category == UIInventory.FilterType.TravelForm || this.Category == UIInventory.FilterType.Tokens || this.Category == UIInventory.FilterType.Resources;
		this.BackgroundSprite.color = (flag ? UIItemCategoryTab.specialColor : UIItemCategoryTab.normalColor);
		this.CategoryButton.defaultColor = ((quantity == 0) ? new Color32(75, 75, 75, byte.MaxValue) : Color.white);
	}

	// Token: 0x04002BF4 RID: 11252
	public static readonly Color32 normalColor = new Color32(0, 0, 0, byte.MaxValue);

	// Token: 0x04002BF5 RID: 11253
	public static readonly Color32 specialColor = new Color32(19, 19, 29, byte.MaxValue);

	// Token: 0x04002BF6 RID: 11254
	public UIButton CategoryButton;

	// Token: 0x04002BF7 RID: 11255
	public UISprite CategoryIcon;

	// Token: 0x04002BF8 RID: 11256
	public UISprite BackgroundSprite;

	// Token: 0x04002BF9 RID: 11257
	public UISprite ActiveSprite;

	// Token: 0x04002BFA RID: 11258
	public UIInventory.FilterType Category;
}
