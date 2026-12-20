using System;

// Token: 0x0200005F RID: 95
public class ItemModifier
{
	// Token: 0x06000253 RID: 595 RVA: 0x0000F9C7 File Offset: 0x0000DBC7
	public static void OpenAugmentGraph(ItemModifier modifier)
	{
		AugmentGraph.Show(modifier, null);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
	public static string getModifierIcon(int modifierRarity)
	{
		switch (modifierRarity)
		{
		case 2:
			return "Modifier_Rare_Icon_green";
		case 3:
			return "Modifier_Rare_Icon_blue";
		case 4:
			return "Modifier_Rare_Icon_purple";
		case 5:
			return "Modifier_Rare_Icon_red";
		case 6:
			return "Modifier_Rare_Icon_diamond";
		default:
			return "";
		}
	}

	// Token: 0x040001C6 RID: 454
	public int id;

	// Token: 0x040001C7 RID: 455
	public string name;

	// Token: 0x040001C8 RID: 456
	public float maxHealth;

	// Token: 0x040001C9 RID: 457
	public float attack;

	// Token: 0x040001CA RID: 458
	public float armor;

	// Token: 0x040001CB RID: 459
	public float evasion;

	// Token: 0x040001CC RID: 460
	public float crit;

	// Token: 0x040001CD RID: 461
	public float haste;

	// Token: 0x040001CE RID: 462
	public ItemModifier.ModifierRarity rarity;

	// Token: 0x02000901 RID: 2305
	public enum ModifierRarity
	{
		// Token: 0x04003B9F RID: 15263
		common = 1,
		// Token: 0x04003BA0 RID: 15264
		uncommon,
		// Token: 0x04003BA1 RID: 15265
		rare,
		// Token: 0x04003BA2 RID: 15266
		epic,
		// Token: 0x04003BA3 RID: 15267
		legendary,
		// Token: 0x04003BA4 RID: 15268
		mythic
	}
}
