using System;
using Assets.Scripts.NetworkClient.CommClasses;
using Assets.Scripts.UI;
using StatCurves;
using UnityEngine;

// Token: 0x02000688 RID: 1672
public class UIInventoryItemDetail : MonoBehaviour
{
	// Token: 0x06002DBE RID: 11710 RVA: 0x0012319C File Offset: 0x0012139C
	public void OnEnable()
	{
		Session.MyPlayerData.ItemEquipped += this.OnItemUpdate;
		Session.MyPlayerData.ItemUnequipped += this.OnItemUpdate;
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnEquip.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnCostume.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnUnequip.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnDelete.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnBtnDeleteClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnEquipToSlot.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnEquipToSlotClick));
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x001232FC File Offset: 0x001214FC
	public void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ItemEquipped -= this.OnItemUpdate;
			Session.MyPlayerData.ItemUnequipped -= this.OnItemUpdate;
		}
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnEquip.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnCostume.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnUnequip.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnBtnActionClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnDelete.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnBtnDeleteClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnEquipToSlot.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnEquipToSlotClick));
	}

	// Token: 0x06002DC0 RID: 11712 RVA: 0x00123464 File Offset: 0x00121664
	public void LoadInventoryItem(InventoryItem item)
	{
		this.Visible = true;
		this.SelectActionSlotWindow.SetActive(false);
		this.item = item;
		this.btnEquip.gameObject.SetActive(false);
		this.btnCostume.gameObject.SetActive(false);
		this.btnUnequip.gameObject.SetActive(false);
		this.lblName.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-]"
		});
		this.Icon.spriteName = item.Icon;
		if (this.ClassIcon != null)
		{
			this.ClassIcon.gameObject.SetActive(!string.IsNullOrEmpty(item.IconFg));
			this.ClassIcon.spriteName = item.IconFg;
		}
		this.SprGuardian.gameObject.SetActive(item.IsGuardian);
		this.lblLevel.text = item.GetTagline(false);
		if (item.HasStats)
		{
			this.InfusionParent.SetActive(true);
			this.lblInfusionText.text = item.PowerOffset.ToString() + "/" + item.InvTimesInfusable.ToString();
			if (item.modifier.rarity >= ItemModifier.ModifierRarity.uncommon)
			{
				this.lblModifierName.gameObject.SetActive(true);
				this.lblModifierNameNoSprite.gameObject.SetActive(false);
				this.modifierIcon.gameObject.SetActive(true);
				this.lblModifierName.text = item.modifier.name;
				int rarity = (int)item.modifier.rarity;
				this.modifierIcon.spriteName = this.setModifierIcon(rarity);
			}
			else
			{
				this.modifierIcon.gameObject.SetActive(false);
				this.lblModifierName.gameObject.SetActive(false);
				this.lblModifierNameNoSprite.gameObject.SetActive(true);
				this.lblModifierNameNoSprite.text = item.modifier.name;
			}
		}
		else
		{
			this.modifierIcon.gameObject.SetActive(false);
			this.lblModifierName.gameObject.SetActive(false);
			this.lblModifierNameNoSprite.gameObject.SetActive(false);
			this.InfusionParent.SetActive(false);
		}
		this.lblStats.gameObject.SetActive(item.HasStats);
		this.lblStats.text = Session.MyPlayerData.GetComparisonStatText(item);
		this.lblDesc.text = item.GetDescription();
		if (item.GetCombatPower() > 0 && item.Type != ItemType.Map && item.Type != ItemType.HouseItem)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = item.GetCombatPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else if (item.GetTradeSkillPower() > 0)
		{
			this.PowerParent.SetActive(true);
			this.lblPowerNumeric.text = item.GetTradeSkillPower().ToString();
			this.lblPowerText.ResetAndUpdateAnchors();
		}
		else
		{
			this.PowerParent.SetActive(false);
		}
		if (item.IsEquipType)
		{
			if (item.IsEquipped)
			{
				this.mode = UIInventoryItemDetail.Mode.Unequip;
				this.btnUnequip.gameObject.SetActive(true);
				this.lblUnequip.text = "Unequip";
			}
			else
			{
				this.mode = UIInventoryItemDetail.Mode.Equip;
				this.btnEquip.gameObject.SetActive(true);
				this.btnCostume.gameObject.SetActive(item.Type != ItemType.Pet);
				this.btnEquip.isEnabled = (item.HasStats || (item.IsTool && !item.IsCosmetic) || item.Type == ItemType.Pet);
			}
			this.CurrentEquip.text = this.FindCurrentEquip();
			this.CurrentCosmetic.text = this.FindCurrentCosmetic();
		}
		else if (item.IsUsable)
		{
			this.btnUnequip.gameObject.SetActive(true);
			this.lblUnequip.text = (item.IsUsable ? "Use" : (InterfaceColors.Chat.Red.ToBBCode() + "Level " + item.DisplayLevel.ToString()));
		}
		this.btnEquipToSlot.gameObject.SetActive(item.IsUsable);
		this.btnUnequip.isEnabled = (item.IsEquipType || item.IsUsable);
		this.btnPreview.isEnabled = item.HasPreview;
		this.table.Reposition();
		this.ButtonTable.Reposition();
		this.btnDelete.normalSprite = ((item.IsLootBoxItem && item.IsRemovable) ? "Shard-Recycle" : "Icon_Trash");
		UIScrollView descriptionScroll = this.DescriptionScroll;
		if (descriptionScroll == null)
		{
			return;
		}
		descriptionScroll.ResetPosition();
	}

	// Token: 0x06002DC1 RID: 11713 RVA: 0x0012393C File Offset: 0x00121B3C
	private string FindCurrentEquip()
	{
		EquipItemSlot slot = this.item.IsWeapon ? EquipItemSlot.Weapon : this.item.EquipSlot;
		InventoryItem equippedItem = Session.MyPlayerData.GetEquippedItem(slot);
		if (equippedItem != null)
		{
			return "[b]Currently[/b] " + equippedItem.Name;
		}
		return "[b]Currently[/b] None";
	}

	// Token: 0x06002DC2 RID: 11714 RVA: 0x0012398C File Offset: 0x00121B8C
	private string FindCurrentCosmetic()
	{
		InventoryItem cosmeticItem = Session.MyPlayerData.GetCosmeticItem(this.item.EquipSlot);
		if (cosmeticItem != null)
		{
			return "[b]Currently[/b] " + cosmeticItem.Name;
		}
		return "[b]Currently[/b] None";
	}

	// Token: 0x170004BE RID: 1214
	// (get) Token: 0x06002DC3 RID: 11715 RVA: 0x001239C8 File Offset: 0x00121BC8
	// (set) Token: 0x06002DC4 RID: 11716 RVA: 0x001239D0 File Offset: 0x00121BD0
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x06002DC5 RID: 11717 RVA: 0x001239F3 File Offset: 0x00121BF3
	public virtual void OnCloseClick(GameObject go)
	{
		this.Close();
		Action action = this.onClose;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06002DC6 RID: 11718 RVA: 0x00123A0B File Offset: 0x00121C0B
	public void Close()
	{
		this.SelectActionSlotWindow.SetActive(false);
		this.Visible = false;
	}

	// Token: 0x06002DC7 RID: 11719 RVA: 0x00123A20 File Offset: 0x00121C20
	private void OnBtnActionClick(GameObject go)
	{
		Player me = Entities.Instance.me;
		if (this.item.Type != ItemType.Pet && this.item.IsUsable)
		{
			if (this.item.IsGuardian && !Session.MyPlayerData.IsGuardian())
			{
				this.ConfirmGuardian();
				return;
			}
			if (this.item.Level > me.Level)
			{
				Notification.ShowText("Requires Level " + this.item.Level.ToString() + " to use", 3f);
				return;
			}
			Game.Instance.SendItemUseRequest(this.item);
			return;
		}
		else
		{
			if (me.serverState == Entity.State.InCombat)
			{
				Notification.ShowText("Cannot change gear during combat.", 3f);
				return;
			}
			if (me.serverState == Entity.State.Dead)
			{
				Notification.ShowText("Cannot change gear while you are dead.", 3f);
				return;
			}
			if (me.serverState == Entity.State.Interacting)
			{
				Notification.ShowText("Cannot change gear while interacting.", 3f);
				return;
			}
			bool flag = go.name == "ButtonEquip";
			if (this.mode != UIInventoryItemDetail.Mode.Equip)
			{
				if (this.mode == UIInventoryItemDetail.Mode.Unequip)
				{
					if (this.item.IsWeapon && this.item.IsStatEquip)
					{
						Notification.ShowText("Weapons cannot be unequipped.", 3f);
						return;
					}
					EquipItemSlot weaponRequired = me.baseAsset.WeaponRequired;
					InventoryItem equippedItem = Session.MyPlayerData.GetEquippedItem(EquipItemSlot.Weapon);
					if (equippedItem != null && this.item.IsCosmeticEquip && this.item.EquipSlot == weaponRequired && equippedItem.EquipSlot != weaponRequired)
					{
						Notification.ShowText("Your current class requires a Cosmetic " + Item.GetSlotText(weaponRequired) + " to be equipped.", 3f);
						return;
					}
					Game.Instance.SendUnequipRequest(this.item.CharItemID);
				}
				return;
			}
			if (this.item.IsGuardian && !Session.MyPlayerData.IsGuardian())
			{
				this.ConfirmGuardian();
				return;
			}
			if (this.item.IsTool && this.item.TradeSkillLevel > me.tradeSkillLevel[this.item.TradeSkillID])
			{
				Notification.ShowText(string.Concat(new string[]
				{
					"Requires ",
					Enum.GetName(typeof(TradeSkillType), this.item.TradeSkillID),
					" Level ",
					this.item.TradeSkillLevel.ToString(),
					" to equip"
				}), 3f);
				return;
			}
			if (this.item.Level > me.Level)
			{
				Notification.ShowText("Requires Level " + this.item.Level.ToString() + " to equip", 3f);
				return;
			}
			InventoryItem.Equip equipId = flag ? InventoryItem.Equip.Stat : InventoryItem.Equip.Cosmetic;
			Game.Instance.SendEquipRequest(this.item.CharItemID, equipId);
			return;
		}
	}

	// Token: 0x06002DC8 RID: 11720 RVA: 0x00123CE9 File Offset: 0x00121EE9
	private void ConfirmGuardian()
	{
		Confirmation.Show("Guardian Only", "You need to be a Guardian to use this item, would you like to become a Guardian?", delegate(bool b)
		{
			if (b)
			{
				UIIAPStore.Show(false);
			}
		}, false, true, false);
	}

	// Token: 0x06002DC9 RID: 11721 RVA: 0x00123D1C File Offset: 0x00121F1C
	private void OnBtnDeleteClick(GameObject go)
	{
		if (this.item.IsEquipped)
		{
			Notification.ShowText("Item is currently equipped.", 3f);
		}
		ItemActionBadge itemActionBadge = this.item.Action as ItemActionBadge;
		if (itemActionBadge != null && !Session.MyPlayerData.HasBadgeID(itemActionBadge.BadgeID))
		{
			Notification.ShowText("You cannot delete this item, try using it instead!", 3f);
			return;
		}
		if (!this.item.IsRemovable)
		{
			Notification.ShowText("Item cannot be deleted.", 3f);
			return;
		}
		if (this.item.IsLootBoxItem)
		{
			Confirmation.Show("Confirm", string.Concat(new string[]
			{
				"Convert [",
				this.item.RarityColor,
				"]'",
				this.item.Name,
				"'[-] into ",
				Item.GetLootBoxItemTokenSellPrice(this.item.Rarity).ToString(),
				" Treasure Shards?"
			}), new Action<bool>(this.ConfirmationDust), false, true, false);
			return;
		}
		if (this.item.Qty > 1)
		{
			Confirmation.Show("Confirm", string.Concat(new string[]
			{
				"Delete [",
				this.item.RarityColor,
				"]'",
				this.item.Name,
				" x",
				this.item.Qty.ToString(),
				"'[-]?"
			}), new Action<bool>(this.ConfirmationCallback), false, true, false);
			return;
		}
		Confirmation.Show("Confirm", string.Concat(new string[]
		{
			"Delete [",
			this.item.RarityColor,
			"]'",
			this.item.Name,
			"'[-]?"
		}), new Action<bool>(this.ConfirmationCallback), false, true, false);
	}

	// Token: 0x06002DCA RID: 11722 RVA: 0x00123EFB File Offset: 0x001220FB
	public void OnPreviewClick()
	{
		if (this.item.Type == ItemType.Map)
		{
			Confirmation.Show("Join Preview Map?", "You will be taken to a preview of this map, are you sure you'd like to join?", delegate(bool ok)
			{
				if (ok)
				{
					AEC.getInstance().sendRequest(new RequestHouseCommand(Com.CmdHousing.MapPreview, 0, this.item.ID, 0, 0));
				}
			}, false, true, false);
			return;
		}
		UIPreview.Show(this.item);
	}

	// Token: 0x06002DCB RID: 11723 RVA: 0x00123F36 File Offset: 0x00122136
	public void OnEquipToSlotClick(GameObject go)
	{
		if (this.item.IsUsable)
		{
			if (!this.SelectActionSlotWindow.activeSelf)
			{
				this.SelectActionSlotWindow.SetActive(true);
				return;
			}
			this.SelectActionSlotWindow.SetActive(false);
		}
	}

	// Token: 0x06002DCC RID: 11724 RVA: 0x00123F6C File Offset: 0x0012216C
	public void EquipToSlot(ActionBar.ActionSlotNumber slotNumber)
	{
		this.SelectActionSlotWindow.SetActive(false);
		InventoryItem inventoryItem = this.GetItem();
		if (inventoryItem == null)
		{
			return;
		}
		Session.MyPlayerData.EquipItemToActionBar(inventoryItem, slotNumber);
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x00123F9C File Offset: 0x0012219C
	public InventoryItem GetItem()
	{
		return this.item;
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x00123FA4 File Offset: 0x001221A4
	private void OnBtnUseClick(GameObject go)
	{
		Game.Instance.SendItemUseRequest(this.item);
	}

	// Token: 0x06002DCF RID: 11727 RVA: 0x00123FB6 File Offset: 0x001221B6
	private void ConfirmationCallback(bool confirm)
	{
		if (confirm)
		{
			Game.Instance.SendItemRemoveRequest(this.item.CharItemID);
		}
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x00123FD0 File Offset: 0x001221D0
	private void ConfirmationDust(bool confirm)
	{
		if (confirm)
		{
			Game.Instance.SendItemDustRequest(this.item.CharItemID);
		}
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x00123FEA File Offset: 0x001221EA
	private void OnItemUpdate(InventoryItem iItem)
	{
		if (this.item == iItem)
		{
			this.LoadInventoryItem(iItem);
		}
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x00123FFC File Offset: 0x001221FC
	public string setModifierIcon(int modifierRarity)
	{
		return ItemModifier.getModifierIcon(modifierRarity);
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x00124004 File Offset: 0x00122204
	public void openGraph()
	{
		ItemModifier.OpenAugmentGraph(this.item.modifier);
	}

	// Token: 0x04002BA1 RID: 11169
	public Action onClose;

	// Token: 0x04002BA2 RID: 11170
	public UIButton btnClose;

	// Token: 0x04002BA3 RID: 11171
	public UIButton btnDelete;

	// Token: 0x04002BA4 RID: 11172
	public UIButton btnPreview;

	// Token: 0x04002BA5 RID: 11173
	public UIButton btnEquip;

	// Token: 0x04002BA6 RID: 11174
	public UIButton btnCostume;

	// Token: 0x04002BA7 RID: 11175
	public UIButton btnUnequip;

	// Token: 0x04002BA8 RID: 11176
	public UIButton btnEquipToSlot;

	// Token: 0x04002BA9 RID: 11177
	public UILabel lblName;

	// Token: 0x04002BAA RID: 11178
	public UILabel lblLevel;

	// Token: 0x04002BAB RID: 11179
	public UILabel lblStats;

	// Token: 0x04002BAC RID: 11180
	public UILabel lblDesc;

	// Token: 0x04002BAD RID: 11181
	public UILabel lblUnequip;

	// Token: 0x04002BAE RID: 11182
	public UILabel CurrentEquip;

	// Token: 0x04002BAF RID: 11183
	public UILabel CurrentCosmetic;

	// Token: 0x04002BB0 RID: 11184
	public UILabel lblPowerNumeric;

	// Token: 0x04002BB1 RID: 11185
	public UILabel lblPowerText;

	// Token: 0x04002BB2 RID: 11186
	public UILabel lblInfusionText;

	// Token: 0x04002BB3 RID: 11187
	public UILabel lblModifierName;

	// Token: 0x04002BB4 RID: 11188
	public UILabel lblModifierNameNoSprite;

	// Token: 0x04002BB5 RID: 11189
	public UISprite Icon;

	// Token: 0x04002BB6 RID: 11190
	public UISprite SprGuardian;

	// Token: 0x04002BB7 RID: 11191
	public UISprite SprDelete;

	// Token: 0x04002BB8 RID: 11192
	public UISprite ClassIcon;

	// Token: 0x04002BB9 RID: 11193
	public UISprite modifierIcon;

	// Token: 0x04002BBA RID: 11194
	public UITable table;

	// Token: 0x04002BBB RID: 11195
	public UITable ButtonTable;

	// Token: 0x04002BBC RID: 11196
	public UIInventory UIInventory;

	// Token: 0x04002BBD RID: 11197
	public UIScrollView DescriptionScroll;

	// Token: 0x04002BBE RID: 11198
	public GameObject SelectActionSlotWindow;

	// Token: 0x04002BBF RID: 11199
	public GameObject PowerParent;

	// Token: 0x04002BC0 RID: 11200
	public GameObject InfusionParent;

	// Token: 0x04002BC1 RID: 11201
	private InventoryItem item;

	// Token: 0x04002BC2 RID: 11202
	private UIInventoryItemDetail.Mode mode;

	// Token: 0x04002BC3 RID: 11203
	private bool visible = true;

	// Token: 0x02000D39 RID: 3385
	private enum Mode
	{
		// Token: 0x04004DC7 RID: 19911
		Equip,
		// Token: 0x04004DC8 RID: 19912
		Unequip
	}
}
