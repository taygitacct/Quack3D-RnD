using System;
using UnityEngine;

// Token: 0x02000673 RID: 1651
public class UIGuildShopItem : UIItem
{
	// Token: 0x06002C6D RID: 11373 RVA: 0x0011A274 File Offset: 0x00118474
	public void Init(Item item, int currentLevel, int levelRequired, UIGuildShopItem.GuildPowerCategory guildPowerCategory)
	{
		this.item = item;
		this.ItemNameLabel.text = item.Name;
		this.CostLabel.text = item.Cost.ToString();
		this.BuffListLabel.text = item.GetDescriptionForGuildPower().Trim();
		this.ArmorBoostIcon.SetActive(false);
		this.XpBoostIcon.SetActive(false);
		this.GoldBoostIcon.SetActive(false);
		this.AttackBoostIcon.SetActive(false);
		this.guildPowerCategory = guildPowerCategory;
		switch (guildPowerCategory)
		{
		case UIGuildShopItem.GuildPowerCategory.Armor:
			this.ArmorBoostIcon.SetActive(true);
			break;
		case UIGuildShopItem.GuildPowerCategory.Xp:
			this.XpBoostIcon.SetActive(true);
			break;
		case UIGuildShopItem.GuildPowerCategory.Gold:
			this.GoldBoostIcon.SetActive(true);
			break;
		case UIGuildShopItem.GuildPowerCategory.Attack:
			this.AttackBoostIcon.SetActive(true);
			break;
		}
		if (currentLevel < levelRequired)
		{
			this.BuyButtonSprite.color = Color.black;
			this.BuyButton.enabled = false;
			this.BuyLabel.color = Color.gray;
			this.LevelRequiredLabel.gameObject.SetActive(true);
			this.Lock.SetActive(true);
			this.LevelRequiredLabel.text = "LVL " + levelRequired.ToString();
			this.ItemNameLabel.color = new Color(0.1f, 0.1f, 0.1f, 1f);
		}
	}

	// Token: 0x06002C6E RID: 11374 RVA: 0x0011A3DC File Offset: 0x001185DC
	public void BuyButtonClicked()
	{
		UIGuild.ClickedItemPowerCategory = this.guildPowerCategory;
		this.uiGuild.ShowBuyConfirmation(this.item);
	}

	// Token: 0x04002A67 RID: 10855
	public UILabel ItemNameLabel;

	// Token: 0x04002A68 RID: 10856
	public UILabel BuffListLabel;

	// Token: 0x04002A69 RID: 10857
	public UILabel CostLabel;

	// Token: 0x04002A6A RID: 10858
	public UILabel LevelRequiredLabel;

	// Token: 0x04002A6B RID: 10859
	public Item item;

	// Token: 0x04002A6C RID: 10860
	public UIGuild uiGuild;

	// Token: 0x04002A6D RID: 10861
	public GameObject BuyButtonObject;

	// Token: 0x04002A6E RID: 10862
	public UIButton BuyButton;

	// Token: 0x04002A6F RID: 10863
	public UILabel BuyLabel;

	// Token: 0x04002A70 RID: 10864
	public GameObject GoldIcon;

	// Token: 0x04002A71 RID: 10865
	public UISprite BuyButtonSprite;

	// Token: 0x04002A72 RID: 10866
	public GameObject Lock;

	// Token: 0x04002A73 RID: 10867
	public GameObject ArmorBoostIcon;

	// Token: 0x04002A74 RID: 10868
	public GameObject XpBoostIcon;

	// Token: 0x04002A75 RID: 10869
	public GameObject GoldBoostIcon;

	// Token: 0x04002A76 RID: 10870
	public GameObject AttackBoostIcon;

	// Token: 0x04002A77 RID: 10871
	private UIGuildShopItem.GuildPowerCategory guildPowerCategory;

	// Token: 0x02000D20 RID: 3360
	public enum GuildPowerCategory
	{
		// Token: 0x04004D26 RID: 19750
		Armor,
		// Token: 0x04004D27 RID: 19751
		Xp,
		// Token: 0x04004D28 RID: 19752
		Gold,
		// Token: 0x04004D29 RID: 19753
		Attack
	}
}
