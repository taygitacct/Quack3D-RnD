using System;
using System.Collections;
using StatCurves;
using UnityEngine;

// Token: 0x020006E3 RID: 1763
public class UIAugmentRerollDetail : MonoBehaviour
{
	// Token: 0x170004FF RID: 1279
	// (get) Token: 0x06003386 RID: 13190 RVA: 0x0016A3BF File Offset: 0x001685BF
	// (set) Token: 0x06003387 RID: 13191 RVA: 0x0016A3C6 File Offset: 0x001685C6
	public static UIAugmentRerollDetail Instance { get; private set; }

	// Token: 0x06003388 RID: 13192 RVA: 0x0016A3D0 File Offset: 0x001685D0
	public void init(UIItem _item, float _hpControl, float _attackControl, float _armorControl, float _evasionControl, float _critControl, float _hasteControl)
	{
		this.hpControl = _hpControl;
		this.attackControl = _attackControl;
		this.armorControl = _armorControl;
		this.evasionControl = _evasionControl;
		this.critControl = _critControl;
		this.hasteControl = _hasteControl;
		this.item.Init(_item.Item);
		this.canReroll = true;
		InventoryItem inventoryItem = _item.Item as InventoryItem;
		if (inventoryItem != null)
		{
			this.invItem = inventoryItem;
		}
		this.confirmButton.SetActive(false);
		this.powerLabel.text = this.item.Item.GetCombatPower().ToString();
		this.modifierLabel.text = this.item.modifier.name;
		this.infusionLabel.text = this.item.Item.PowerOffset.ToString() + "/" + this.item.Item.DisplayTimesInfusable.ToString();
		this.goldCost = Modifiers.GetRerollCost(this.item.Item.Level, (int)this.item.Item.Rarity);
		this.goldCostLabel.text = this.goldCost.ToString();
		this.resultModiferSprite.gameObject.SetActive(false);
		this.resultModifierLabel.gameObject.SetActive(false);
		base.StartCoroutine(this.showMeTheOdds());
	}

	// Token: 0x06003389 RID: 13193 RVA: 0x0016A538 File Offset: 0x00168738
	private void augmentRerolled(ItemModifier mod)
	{
		Session.MyPlayerData.modifierRerolled -= this.augmentRerolled;
		this.resultModiferSprite.gameObject.SetActive(true);
		this.resultModifierLabel.gameObject.SetActive(true);
		this.newItemMod = mod;
		this.resultModifierLabel.text = mod.name;
		this.CalculateDiffs();
		if (mod.rarity < ItemModifier.ModifierRarity.uncommon)
		{
			this.resultModiferSprite.gameObject.SetActive(false);
		}
		else
		{
			this.resultModiferSprite.spriteName = ItemModifier.getModifierIcon((int)mod.rarity);
			this.resultModiferSprite.gameObject.SetActive(true);
		}
		base.StartCoroutine(this.rollDelay());
		this.confirmButton.SetActive(true);
	}

	// Token: 0x0600338A RID: 13194 RVA: 0x0016A5F7 File Offset: 0x001687F7
	public void sendRerollRequestSafe()
	{
		if (this.newItemMod != null && this.canReroll && this.newItemMod.rarity >= ItemModifier.ModifierRarity.legendary)
		{
			this.rerollWarningBox.SetActive(true);
			return;
		}
		this.SendRerollRequest();
	}

	// Token: 0x0600338B RID: 13195 RVA: 0x0016A62C File Offset: 0x0016882C
	public void SendRerollRequest()
	{
		if (Session.MyPlayerData.Gold < this.goldCost)
		{
			Notification.ShowText("Not enough gold!", 3f);
			Chat.Notify("Not Enough Gold", "[eb2009]", Chat.FilterType.Notification);
			return;
		}
		if (this.canReroll)
		{
			this.closeRerollWarningWindow();
			this.canReroll = false;
			Game.Instance.SendItemModiferRerollRequest(this.invItem);
			Session.MyPlayerData.modifierRerolled += this.augmentRerolled;
		}
	}

	// Token: 0x0600338C RID: 13196 RVA: 0x0016A6A6 File Offset: 0x001688A6
	public void openGraph()
	{
		ItemModifier.OpenAugmentGraph(this.invItem.modifier);
	}

	// Token: 0x0600338D RID: 13197 RVA: 0x0016A6B8 File Offset: 0x001688B8
	public void openGraphResult()
	{
		ItemModifier.OpenAugmentGraph(this.newItemMod);
	}

	// Token: 0x0600338E RID: 13198 RVA: 0x0016A6C5 File Offset: 0x001688C5
	public void closeRerollWarningWindow()
	{
		if (this.rerollWarningBox.activeSelf)
		{
			this.rerollWarningBox.SetActive(false);
		}
	}

	// Token: 0x0600338F RID: 13199 RVA: 0x0016A6E0 File Offset: 0x001688E0
	private IEnumerator showMeTheOdds()
	{
		Vector3 t = this.oddsMenu.transform.position;
		float speed = 8f;
		while (this.oddsMenu.transform.position.x >= this.goalPos.transform.position.x)
		{
			this.oddsMenu.transform.position = new Vector3(Mathf.Lerp(this.oddsMenu.transform.position.x, this.goalPos.position.x, Time.deltaTime * speed), t.y, t.z);
			yield return new WaitForSeconds(0.01f);
		}
		yield break;
	}

	// Token: 0x06003390 RID: 13200 RVA: 0x0016A6EF File Offset: 0x001688EF
	private IEnumerator rollDelay()
	{
		yield return new WaitForSeconds(0.2f);
		this.canReroll = true;
		yield break;
	}

	// Token: 0x06003391 RID: 13201 RVA: 0x0016A700 File Offset: 0x00168900
	public void CalculateDiffs()
	{
		ItemModifier modifier = this.item.modifier;
		this.rerollGraphDetail.DisplayStatBar(modifier.maxHealth - this.newItemMod.maxHealth, 1, this.getModifierNumericalStatDiff(Stat.MaxHealth, this.hpControl, modifier.maxHealth, this.newItemMod.maxHealth));
		this.rerollGraphDetail.DisplayStatBar(modifier.attack - this.newItemMod.attack, 2, this.getModifierNumericalStatDiff(Stat.Attack, this.attackControl, modifier.attack, this.newItemMod.attack));
		this.rerollGraphDetail.DisplayStatBar(modifier.armor - this.newItemMod.armor, 3, this.getModifierNumericalStatDiff(Stat.Armor, this.armorControl, modifier.armor, this.newItemMod.armor));
		this.rerollGraphDetail.DisplayStatBar(modifier.evasion - this.newItemMod.evasion, 4, this.getModifierNumericalStatDiff(Stat.Evasion, this.evasionControl, modifier.evasion, this.newItemMod.evasion));
		this.rerollGraphDetail.DisplayStatBar(modifier.crit - this.newItemMod.crit, 5, this.getModifierNumericalStatDiff(Stat.Crit, this.critControl, modifier.crit, this.newItemMod.crit));
		this.rerollGraphDetail.DisplayStatBar(modifier.haste - this.newItemMod.haste, 6, this.getModifierNumericalStatDiff(Stat.Haste, this.hasteControl, modifier.haste, this.newItemMod.haste));
	}

	// Token: 0x06003392 RID: 13202 RVA: 0x0016A884 File Offset: 0x00168A84
	public float getModifierNumericalStatDiff(Stat stat, float control, float curModStat, float newModStat)
	{
		int num = (int)ItemRarity.GetItemRarity(this.item.Item.Rarity).levelDiff;
		return GameCurves.GetRealItemStatValue(stat, (float)Math.Round((double)control, 2) + (float)Math.Round((double)curModStat, 2), this.item.Item.EquipSlot, (float)(this.item.Item.Level + num) + (float)this.item.Item.PowerOffset / 20f) - GameCurves.GetRealItemStatValue(stat, (float)Math.Round((double)control, 2) + (float)Math.Round((double)newModStat, 2), this.item.Item.EquipSlot, (float)(this.item.Item.Level + num) + (float)this.item.Item.PowerOffset / 20f);
	}

	// Token: 0x04003164 RID: 12644
	public UIItem item;

	// Token: 0x04003165 RID: 12645
	public InventoryItem invItem;

	// Token: 0x04003166 RID: 12646
	public UIRerollGraphDetail rerollGraphDetail;

	// Token: 0x04003167 RID: 12647
	private int ID;

	// Token: 0x04003168 RID: 12648
	public GameObject oddsMenu;

	// Token: 0x04003169 RID: 12649
	public GameObject confirmButton;

	// Token: 0x0400316A RID: 12650
	public GameObject rerollWarningBox;

	// Token: 0x0400316B RID: 12651
	[SerializeField]
	private Transform goalPos;

	// Token: 0x0400316C RID: 12652
	public UILabel nameLabel;

	// Token: 0x0400316D RID: 12653
	public UILabel powerLabel;

	// Token: 0x0400316E RID: 12654
	public UILabel modifierLabel;

	// Token: 0x0400316F RID: 12655
	public UILabel infusionLabel;

	// Token: 0x04003170 RID: 12656
	public UILabel goldCostLabel;

	// Token: 0x04003171 RID: 12657
	public UILabel resultModifierLabel;

	// Token: 0x04003172 RID: 12658
	public UISprite iconSprite;

	// Token: 0x04003173 RID: 12659
	public UISprite ModifierSprite;

	// Token: 0x04003174 RID: 12660
	public UISprite resultModiferSprite;

	// Token: 0x04003175 RID: 12661
	public ItemModifier newItemMod;

	// Token: 0x04003176 RID: 12662
	private int goldCost;

	// Token: 0x04003177 RID: 12663
	private bool canReroll;

	// Token: 0x04003178 RID: 12664
	private float hpControl;

	// Token: 0x04003179 RID: 12665
	private float attackControl;

	// Token: 0x0400317A RID: 12666
	private float armorControl;

	// Token: 0x0400317B RID: 12667
	private float evasionControl;

	// Token: 0x0400317C RID: 12668
	private float critControl;

	// Token: 0x0400317D RID: 12669
	private float hasteControl;
}
