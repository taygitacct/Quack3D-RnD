using System;
using System.Collections.Generic;

// Token: 0x020005C1 RID: 1473
public class Categories
{
	// Token: 0x040022E0 RID: 8928
	public static readonly Dictionary<Categories.ItemCategory, string> ItemCategoryIcons = new Dictionary<Categories.ItemCategory, string>
	{
		{
			Categories.ItemCategory.All,
			"icon-category-bag"
		},
		{
			Categories.ItemCategory.Equipped,
			"icon-category-bag"
		},
		{
			Categories.ItemCategory.Item,
			"icon-category-bag"
		},
		{
			Categories.ItemCategory.Armor,
			"icon-category-chest"
		},
		{
			Categories.ItemCategory.Belt,
			"icon-category-bellt"
		},
		{
			Categories.ItemCategory.Gloves,
			"icon-category-glove"
		},
		{
			Categories.ItemCategory.Boots,
			"icon-category-shoes"
		},
		{
			Categories.ItemCategory.Shoulders,
			"icon-category-shoulder"
		},
		{
			Categories.ItemCategory.Back,
			"icon-category-cape"
		},
		{
			Categories.ItemCategory.Helm,
			"icon-category-helmets"
		},
		{
			Categories.ItemCategory.Weapon,
			"icon-category-swords"
		},
		{
			Categories.ItemCategory.Consumable,
			"icon-category-potions"
		}
	};

	// Token: 0x040022E1 RID: 8929
	public static readonly Dictionary<Categories.ItemCategory, string> ItemCategoryLabels = new Dictionary<Categories.ItemCategory, string>
	{
		{
			Categories.ItemCategory.All,
			"All Items"
		},
		{
			Categories.ItemCategory.Equipped,
			"Equipped Items"
		},
		{
			Categories.ItemCategory.Item,
			"Items"
		},
		{
			Categories.ItemCategory.Armor,
			"Armor"
		},
		{
			Categories.ItemCategory.Belt,
			"Belts"
		},
		{
			Categories.ItemCategory.Gloves,
			"Gloves"
		},
		{
			Categories.ItemCategory.Boots,
			"Boots"
		},
		{
			Categories.ItemCategory.Shoulders,
			"Shoulders"
		},
		{
			Categories.ItemCategory.Back,
			"Capes"
		},
		{
			Categories.ItemCategory.Helm,
			"Helms"
		},
		{
			Categories.ItemCategory.Weapon,
			"Weapons"
		},
		{
			Categories.ItemCategory.Consumable,
			"Consumables"
		}
	};

	// Token: 0x040022E2 RID: 8930
	public List<InventoryItem> curitems;

	// Token: 0x040022E3 RID: 8931
	private Categories.ItemCategory CurrentSelection;

	// Token: 0x02000BBE RID: 3006
	public enum ItemCategory
	{
		// Token: 0x0400488F RID: 18575
		All,
		// Token: 0x04004890 RID: 18576
		Equipped,
		// Token: 0x04004891 RID: 18577
		Weapon,
		// Token: 0x04004892 RID: 18578
		Wearable,
		// Token: 0x04004893 RID: 18579
		Armor,
		// Token: 0x04004894 RID: 18580
		Helm,
		// Token: 0x04004895 RID: 18581
		Shoulders,
		// Token: 0x04004896 RID: 18582
		Belt,
		// Token: 0x04004897 RID: 18583
		Back,
		// Token: 0x04004898 RID: 18584
		Gloves,
		// Token: 0x04004899 RID: 18585
		Boots,
		// Token: 0x0400489A RID: 18586
		Consumable,
		// Token: 0x0400489B RID: 18587
		Item
	}
}
