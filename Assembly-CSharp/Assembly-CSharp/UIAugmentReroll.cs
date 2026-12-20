using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006E2 RID: 1762
public class UIAugmentReroll : UIMenuWindow
{
	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x06003365 RID: 13157 RVA: 0x00169B56 File Offset: 0x00167D56
	// (set) Token: 0x06003366 RID: 13158 RVA: 0x00169B5D File Offset: 0x00167D5D
	public static UIAugmentReroll Instance { get; private set; }

	// Token: 0x170004FE RID: 1278
	// (get) Token: 0x06003367 RID: 13159 RVA: 0x00169B65 File Offset: 0x00167D65
	// (set) Token: 0x06003368 RID: 13160 RVA: 0x00169B6D File Offset: 0x00167D6D
	public int CurrentBank { get; protected set; }

	// Token: 0x06003369 RID: 13161 RVA: 0x00169B76 File Offset: 0x00167D76
	public static void Load()
	{
		if (UIAugmentReroll.Instance == null)
		{
			UIAugmentReroll.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/AugmentReroll"), UIManager.Instance.transform).GetComponent<UIAugmentReroll>();
			UIAugmentReroll.Instance.Init();
		}
	}

	// Token: 0x0600336A RID: 13162 RVA: 0x00169BB4 File Offset: 0x00167DB4
	public void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnBack.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
	}

	// Token: 0x0600336B RID: 13163 RVA: 0x00169C28 File Offset: 0x00167E28
	public void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnBack.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
	}

	// Token: 0x0600336C RID: 13164 RVA: 0x00169C99 File Offset: 0x00167E99
	public static void Toggle()
	{
		if (UIAugmentReroll.Instance == null)
		{
			UIAugmentReroll.Load();
			return;
		}
		UIAugmentReroll.Instance.Close();
	}

	// Token: 0x0600336D RID: 13165 RVA: 0x00169CB8 File Offset: 0x00167EB8
	public void SwitchToItemPicker()
	{
		this.rerollMainUI.gameObject.SetActive(false);
		this.itemPickerManager.RefreshCurrentItems();
		List<InventoryItem> list = new List<InventoryItem>();
		foreach (InventoryItem inventoryItem in this.currentItems)
		{
			if (inventoryItem.HasStats)
			{
				list.Add(inventoryItem);
			}
		}
		list = (from x in list
		orderby x.GetCombatPower() descending
		select x).ToList<InventoryItem>();
		if (list.Count == 0)
		{
			Notification.ShowText("No valid items!", 3f);
			this.Back();
			return;
		}
		this.windowTitle.text = "Pick item to Augment";
		this.itemPicker.SetActive(true);
		this.itemListTemplate.SetActive(true);
		this.clearTable();
		this.itemPickerManager.populateList(list);
		this.InventoryTable.Reposition();
		this.scrollView.ResetPosition();
		this.itemListTemplate.SetActive(false);
	}

	// Token: 0x0600336E RID: 13166 RVA: 0x00169DDC File Offset: 0x00167FDC
	public void onClickCloseWindow()
	{
		this.Close();
	}

	// Token: 0x0600336F RID: 13167 RVA: 0x00169DE4 File Offset: 0x00167FE4
	public void SwitchToRerollMain(GameObject itemClicked)
	{
		this.windowTitle.text = "Augment Reroll";
		InventoryItem inventoryItem = itemClicked.GetComponent<UIInventoryItem>().Item as InventoryItem;
		if (inventoryItem != null)
		{
			this.itemSelected = inventoryItem;
		}
		this.rerollMainUIManager = this.rerollMainUI.GetComponent<UIAugmentRerollDetail>();
		this.rerollMainUI.SetActive(true);
		this.rerollMainUIManager.init(itemClicked.GetComponent<UIInventoryItem>(), this.itemSelected.MaxHealthControl, this.itemSelected.AttackControl, this.itemSelected.ArmorControl, this.itemSelected.EvasionControl, this.itemSelected.CritControl, this.itemSelected.HasteControl);
		this.itemPicker.SetActive(false);
	}

	// Token: 0x06003370 RID: 13168 RVA: 0x00169E98 File Offset: 0x00168098
	public void ShowConfirmationWindowReroll()
	{
		this.SetUpConfirmationWindow();
		int modifierRarity = this.rerollMainUIManager.item.modifierRarity;
		int rarity = (int)this.rerollMainUIManager.newItemMod.rarity;
		if (modifierRarity < 2)
		{
			this.confirmationModifierOldIcon.gameObject.SetActive(false);
		}
		else
		{
			this.confirmationModifierOldIcon.gameObject.SetActive(true);
			this.confirmationModifierOldIcon.spriteName = ItemModifier.getModifierIcon(modifierRarity);
		}
		if (rarity < 2)
		{
			this.confirmationModifierNewIcon.gameObject.SetActive(false);
		}
		else
		{
			this.confirmationModifierNewIcon.gameObject.SetActive(true);
			this.confirmationModifierNewIcon.spriteName = ItemModifier.getModifierIcon(rarity);
		}
		this.confirmationModifierOldName.text = this.rerollMainUIManager.item.modifier.name;
		this.confirmationModifierNewName.text = this.rerollMainUIManager.resultModifierLabel.text;
	}

	// Token: 0x06003371 RID: 13169 RVA: 0x00169F7A File Offset: 0x0016817A
	public override void OnBackClick(GameObject go)
	{
		this.OpenBackWarning();
	}

	// Token: 0x06003372 RID: 13170 RVA: 0x00169F82 File Offset: 0x00168182
	public void CloseConfirmationWindow()
	{
		this.confirmationWindow.SetActive(false);
	}

	// Token: 0x06003373 RID: 13171 RVA: 0x00169F90 File Offset: 0x00168190
	public void SetUpConfirmationWindow()
	{
		this.confirmationWindow.SetActive(true);
	}

	// Token: 0x06003374 RID: 13172 RVA: 0x00169F9E File Offset: 0x0016819E
	public void RepositionTable()
	{
		this.itemListTable.Reposition();
	}

	// Token: 0x06003375 RID: 13173 RVA: 0x00169FAB File Offset: 0x001681AB
	public void sendRerollConfirm()
	{
		Game.Instance.SendItemModifierRerollConfirmation();
		Session.MyPlayerData.modifierConfirmed += this.rerollConfirmationRecieved;
	}

	// Token: 0x06003376 RID: 13174 RVA: 0x00169FD0 File Offset: 0x001681D0
	public void rerollConfirmationRecieved(InventoryItem item)
	{
		switch (item.modifier.rarity)
		{
		case ItemModifier.ModifierRarity.common:
			AudioManager.PlaySfx("SFX_Common_Augment");
			break;
		case ItemModifier.ModifierRarity.uncommon:
			AudioManager.PlaySfx("SFX_Uncommon_Augment");
			break;
		case ItemModifier.ModifierRarity.rare:
			AudioManager.PlaySfx("SFX_Rare_Augment");
			break;
		case ItemModifier.ModifierRarity.epic:
			AudioManager.PlaySfx("SFX_Epic_Augment");
			break;
		case ItemModifier.ModifierRarity.legendary:
			AudioManager.PlaySfx("SFX_Legendary_Augment");
			break;
		case ItemModifier.ModifierRarity.mythic:
			AudioManager.PlaySfx("SFX_Mythical_Augment");
			break;
		}
		Session.MyPlayerData.modifierConfirmed -= this.rerollConfirmationRecieved;
		this.Close();
	}

	// Token: 0x06003377 RID: 13175 RVA: 0x0016A06D File Offset: 0x0016826D
	protected override void Init()
	{
		base.Init();
		this.Setup();
	}

	// Token: 0x06003378 RID: 13176 RVA: 0x0016A07C File Offset: 0x0016827C
	protected virtual void Setup()
	{
		this.currentItems = (from x in Session.MyPlayerData.allItems[this.CurrentBank]
		where !x.IsHidden
		select x).ToList<InventoryItem>();
		this.uiInventoryItems = new List<UIInventoryItem>();
		this.inventoryItemPool = new ObjectPool<GameObject>(this.itemListTemplate, 0);
		this.itemListTemplate.SetActive(false);
		this.itemPickerManager.init(this.itemListTemplate, this.InventoryTable);
		if (this.lblGold != null)
		{
			this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		}
		if (this.lblMC != null)
		{
			this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		}
		this.Refresh(true);
		this.SwitchToItemPicker();
		AudioManager.PlaySfx("UI_Bag_Open");
	}

	// Token: 0x06003379 RID: 13177 RVA: 0x0016A17E File Offset: 0x0016837E
	public void closeConfrimWindow()
	{
		this.confirmationWindow.SetActive(false);
	}

	// Token: 0x0600337A RID: 13178 RVA: 0x0016A18C File Offset: 0x0016838C
	public override void Close()
	{
		base.Close();
		AudioManager.PlaySfx("UI_Bag_Close");
	}

	// Token: 0x0600337B RID: 13179 RVA: 0x0016A19E File Offset: 0x0016839E
	public override void OnCloseClick(GameObject go)
	{
		this.OpenCloseWarning();
	}

	// Token: 0x0600337C RID: 13180 RVA: 0x0016A1A6 File Offset: 0x001683A6
	public void OpenCloseWarning()
	{
		if (this.rerollMainUIManager.newItemMod != null && this.rerollMainUIManager.newItemMod.rarity > ItemModifier.ModifierRarity.common)
		{
			this.confirmationCloseWindow.SetActive(true);
			return;
		}
		this.Close();
	}

	// Token: 0x0600337D RID: 13181 RVA: 0x0016A1DB File Offset: 0x001683DB
	public void CloseCloseWarning()
	{
		this.confirmationCloseWindow.SetActive(false);
	}

	// Token: 0x0600337E RID: 13182 RVA: 0x0016A1E9 File Offset: 0x001683E9
	public void OpenBackWarning()
	{
		if (this.rerollMainUIManager.newItemMod != null && this.rerollMainUIManager.newItemMod.rarity > ItemModifier.ModifierRarity.common)
		{
			this.confirmationBackWindow.SetActive(true);
			return;
		}
		this.SwitchToItemPicker();
	}

	// Token: 0x0600337F RID: 13183 RVA: 0x0016A21E File Offset: 0x0016841E
	public void CloseBackWarning()
	{
		this.confirmationBackWindow.SetActive(false);
	}

	// Token: 0x06003380 RID: 13184 RVA: 0x0016A22C File Offset: 0x0016842C
	private void ClearAll()
	{
		foreach (UIInventoryItem uiinventoryItem in this.uiInventoryItems)
		{
			uiinventoryItem.gameObject.transform.SetAsLastSibling();
			this.inventoryItemPool.Release(uiinventoryItem.gameObject);
		}
		this.uiInventoryItems.Clear();
		foreach (GameObject obj in this.EquipSlotItems)
		{
			UnityEngine.Object.Destroy(obj);
		}
		this.EquipSlotItems.Clear();
	}

	// Token: 0x06003381 RID: 13185 RVA: 0x0016A2F0 File Offset: 0x001684F0
	protected void Refresh(bool shouldReset = true)
	{
		this.ClearAll();
		this.itemPickerManager.RefreshCurrentItems();
		this.itemListTable.Reposition();
		if (shouldReset)
		{
			this.itemListScroll.ResetPosition();
			return;
		}
		this.itemListScroll.InvalidateBounds();
	}

	// Token: 0x06003382 RID: 13186 RVA: 0x0016A328 File Offset: 0x00168528
	public void clearTable()
	{
		foreach (Transform transform in this.InventoryTable.GetChildList())
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x06003383 RID: 13187 RVA: 0x0016A384 File Offset: 0x00168584
	protected override void Destroy()
	{
		base.Destroy();
		UIAugmentReroll.Instance = null;
	}

	// Token: 0x06003384 RID: 13188 RVA: 0x0016A392 File Offset: 0x00168592
	protected override void Resume()
	{
		base.Resume();
		this.Refresh(true);
	}

	// Token: 0x04003147 RID: 12615
	public List<InventoryItem> currentItems;

	// Token: 0x04003148 RID: 12616
	public List<InventoryItem> displayedItems = new List<InventoryItem>();

	// Token: 0x04003149 RID: 12617
	public GameObject itemListTemplate;

	// Token: 0x0400314A RID: 12618
	public UITable itemListTable;

	// Token: 0x0400314B RID: 12619
	public UIScrollView itemListScroll;

	// Token: 0x0400314C RID: 12620
	private List<UIInventoryItem> uiInventoryItems;

	// Token: 0x0400314D RID: 12621
	protected UIInventoryItem uiSelectedItem;

	// Token: 0x0400314E RID: 12622
	private ObjectPool<GameObject> inventoryItemPool;

	// Token: 0x0400314F RID: 12623
	private List<GameObject> EquipSlotItems = new List<GameObject>();

	// Token: 0x04003150 RID: 12624
	public GameObject itemPicker;

	// Token: 0x04003151 RID: 12625
	public UIAugmentRerollItemPickDetail itemPickerManager;

	// Token: 0x04003152 RID: 12626
	public GameObject rerollMainUI;

	// Token: 0x04003153 RID: 12627
	public UIAugmentRerollDetail rerollMainUIManager;

	// Token: 0x04003154 RID: 12628
	public UILabel windowTitle;

	// Token: 0x04003155 RID: 12629
	public UIScrollView scrollView;

	// Token: 0x04003156 RID: 12630
	public UITable InventoryTable;

	// Token: 0x04003157 RID: 12631
	public GameObject confirmationWindow;

	// Token: 0x04003158 RID: 12632
	public GameObject confirmationCloseWindow;

	// Token: 0x04003159 RID: 12633
	public GameObject confirmationBackWindow;

	// Token: 0x0400315A RID: 12634
	public UISprite confirmationModifierOldIcon;

	// Token: 0x0400315B RID: 12635
	public UISprite confirmationModifierNewIcon;

	// Token: 0x0400315C RID: 12636
	public UILabel confirmationModifierOldName;

	// Token: 0x0400315D RID: 12637
	public UILabel confirmationModifierNewName;

	// Token: 0x0400315E RID: 12638
	public UIAugmentRerollItemPickDetail picker;

	// Token: 0x0400315F RID: 12639
	private InventoryItem itemSelected;

	// Token: 0x04003160 RID: 12640
	private bool recievedCurrency;

	// Token: 0x04003161 RID: 12641
	private bool recievedItem;

	// Token: 0x04003162 RID: 12642
	private InventoryItem cachedItem;
}
