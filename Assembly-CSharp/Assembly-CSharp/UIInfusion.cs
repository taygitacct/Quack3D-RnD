using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x02000680 RID: 1664
public class UIInfusion : UIMenuWindow
{
	// Token: 0x170004B6 RID: 1206
	// (get) Token: 0x06002D37 RID: 11575 RVA: 0x0011EDD6 File Offset: 0x0011CFD6
	// (set) Token: 0x06002D38 RID: 11576 RVA: 0x0011EDDD File Offset: 0x0011CFDD
	public static UIInfusion Instance { get; private set; }

	// Token: 0x170004B7 RID: 1207
	// (get) Token: 0x06002D39 RID: 11577 RVA: 0x0011EDE5 File Offset: 0x0011CFE5
	// (set) Token: 0x06002D3A RID: 11578 RVA: 0x0011EDED File Offset: 0x0011CFED
	public int CurrentBank { get; protected set; }

	// Token: 0x06002D3B RID: 11579 RVA: 0x0011EDF6 File Offset: 0x0011CFF6
	public static void Load()
	{
		if (UIInfusion.Instance == null)
		{
			UIInfusion.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Infusion"), UIManager.Instance.transform).GetComponent<UIInfusion>();
			UIInfusion.Instance.Init();
		}
	}

	// Token: 0x06002D3C RID: 11580 RVA: 0x0011EE32 File Offset: 0x0011D032
	public static void Toggle()
	{
		if (UIInfusion.Instance == null)
		{
			UIInfusion.Load();
			return;
		}
		UIInfusion.Instance.Close();
	}

	// Token: 0x06002D3D RID: 11581 RVA: 0x0011EE54 File Offset: 0x0011D054
	public void SwitchToInitialSelect()
	{
		this.windowTitle.text = "Infusion";
		this.cachedItem = null;
		this.recievedCurrency = false;
		this.recievedItem = false;
		this.initialUI.SetActive(true);
		this.itemPicker.SetActive(false);
		this.infuseUI.SetActive(false);
		this.extractUI.SetActive(false);
		this.confirmationWindow.SetActive(false);
	}

	// Token: 0x06002D3E RID: 11582 RVA: 0x0011EEC4 File Offset: 0x0011D0C4
	public void SwitchToItemPickerInfuse()
	{
		this.RefreshCurrentItems();
		List<InventoryItem> list = new List<InventoryItem>();
		foreach (InventoryItem inventoryItem in this.currentItems)
		{
			if (inventoryItem.HasStats && inventoryItem.PowerOffset < inventoryItem.InvTimesInfusable)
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
			this.SwitchToInitialSelect();
			return;
		}
		this.windowTitle.text = "Pick item to Infuse";
		this.initialUI.SetActive(false);
		this.itemPicker.SetActive(true);
		this.itemListTemplate.SetActive(true);
		this.itemListTemplateExtract.SetActive(false);
		this.clearTable();
		foreach (InventoryItem item in list)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemListTemplate, this.InventoryTable.transform);
			gameObject.GetComponent<UIInventoryItem>().Item = item;
			UIInventoryItem component = gameObject.GetComponent<UIInventoryItem>();
			component.Item = item;
			component.Init(component.Item);
			component.IconEquipped.gameObject.SetActive(false);
			component.IconCostume.gameObject.SetActive(false);
		}
		this.InventoryTable.Reposition();
		this.scrollView.ResetPosition();
		this.itemListTemplate.SetActive(false);
	}

	// Token: 0x06002D3F RID: 11583 RVA: 0x0011F07C File Offset: 0x0011D27C
	public void SwitchToItemPickerExtract()
	{
		this.RefreshCurrentItems();
		List<InventoryItem> list = new List<InventoryItem>();
		foreach (InventoryItem inventoryItem in this.currentItems)
		{
			if (inventoryItem.Level == Session.MyPlayerData.EndGame && !inventoryItem.IsCosmetic && inventoryItem.PowerOffset > 0)
			{
				list.Add(inventoryItem);
			}
		}
		list = (from x in list
		orderby x.GetTradeSkillPower() descending, x.Rarity descending
		select x).ToList<InventoryItem>();
		if (list.Count == 0)
		{
			Notification.ShowText("No valid items!", 3f);
			this.SwitchToInitialSelect();
			return;
		}
		this.windowTitle.text = "Pick item to Extract";
		this.initialUI.SetActive(false);
		this.itemPicker.SetActive(true);
		this.itemListTemplateExtract.SetActive(true);
		this.clearTable();
		foreach (InventoryItem item in list)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemListTemplateExtract, this.InventoryTable.transform);
			gameObject.GetComponent<UIInventoryItem>().Item = item;
			UIInventoryItem component = gameObject.GetComponent<UIInventoryItem>();
			component.Item = item;
			component.Init(component.Item);
			component.IconEquipped.gameObject.SetActive(false);
			component.IconCostume.gameObject.SetActive(false);
		}
		this.InventoryTable.Reposition();
		this.scrollView.ResetPosition();
		this.itemListTemplateExtract.SetActive(false);
		this.itemListTemplate.SetActive(false);
	}

	// Token: 0x06002D40 RID: 11584 RVA: 0x0011F264 File Offset: 0x0011D464
	public void onClickCloseWindow()
	{
		this.Close();
	}

	// Token: 0x06002D41 RID: 11585 RVA: 0x0011F26C File Offset: 0x0011D46C
	public void SwitchToInfusionMain(GameObject itemClicked)
	{
		this.windowTitle.text = "Infusion";
		this.itemSelected = (InventoryItem)itemClicked.GetComponent<UIInventoryItem>().Item;
		this.itemPicker.SetActive(false);
		this.infuseUI.SetActive(true);
		this.infuseUITargetName.text = "[" + this.itemSelected.RarityColor + "]" + this.itemSelected.Name;
		int combatPower = this.itemSelected.GetCombatPower();
		this.infuseUITargetPower.text = "[000000]" + combatPower.ToString();
		this.infuseUITargetIcon.spriteName = this.itemSelected.Icon;
		this.infuseUITargetInfusionCap.text = "[000000]" + this.itemSelected.PowerOffset.ToString() + "/" + this.itemSelected.InvTimesInfusable.ToString();
		if (this.itemSelected.Level == Session.MyPlayerData.EndGame)
		{
			this.infuseUICatalyst.SetActive(true);
			this.infuseUIGoldCost.gameObject.SetActive(false);
			Item item = Items.Get(Session.MyPlayerData.InfusedRuneItemID);
			int itemCount = Session.MyPlayerData.GetItemCount(item.ID);
			int infusionRuneCost = Infusion.GetInfusionRuneCost(this.itemSelected.DisplayPowerOffset);
			this.infuseUICatalystName.text = "[" + item.RarityColor + "]" + item.Name;
			this.infuseUICatalystCost.text = ((itemCount >= infusionRuneCost) ? "[000000]" : "[ad0000]");
			UILabel uilabel = this.infuseUICatalystCost;
			uilabel.text = string.Concat(new string[]
			{
				uilabel.text,
				itemCount.ToString(),
				"[-] / [000000]",
				infusionRuneCost.ToString(),
				"[-]"
			});
			if (itemCount < infusionRuneCost)
			{
				this.grayedOut.SetActive(true);
				this.infuseUIButton.GetComponent<UIButton>().isEnabled = false;
			}
			else if (itemCount >= infusionRuneCost)
			{
				this.grayedOut.SetActive(false);
			}
		}
		else
		{
			this.infuseUIGoldCost.gameObject.SetActive(true);
			this.infuseUICatalyst.SetActive(false);
		}
		Item item2 = new Item(this.itemSelected, 1);
		item2.PowerOffset++;
		item2.RecalculateStats();
		this.infuseUIResultInfusionCap.text = string.Concat(new string[]
		{
			"[005900]",
			item2.PowerOffset.ToString(),
			"[-][000000]/",
			this.itemSelected.InvTimesInfusable.ToString(),
			"[-]"
		});
		this.infuseUIResultIcon.spriteName = item2.Icon;
		this.infuseUIResultPower.text = "[005900]" + (combatPower + 1).ToString() + "[-]";
		this.infuseUIResultName.text = "[" + this.itemSelected.RarityColor + "]" + item2.Name;
		this.infuseUIResultStats.text = Session.MyPlayerData.GetComparisonStatText(item2, this.itemSelected);
		this.infuseUIGoldCost.text = (Infusion.GetInfusionGoldCost(this.itemSelected.PowerOffset, this.itemSelected.Level).ToString() ?? "");
	}

	// Token: 0x06002D42 RID: 11586 RVA: 0x0011F5D8 File Offset: 0x0011D7D8
	public void SwitchToExtractionMain(GameObject itemClicked)
	{
		this.windowTitle.text = "Extraction";
		this.itemSelected = (InventoryItem)itemClicked.GetComponent<UIInventoryItem>().Item;
		this.itemPicker.SetActive(false);
		this.extractUI.SetActive(true);
		int combatPower = this.itemSelected.GetCombatPower();
		this.extractUITargetName.text = "[" + this.itemSelected.RarityColor + "]" + this.itemSelected.Name;
		this.extractUITargetPower.text = combatPower.ToString();
		this.extractUITargetIcon.spriteName = this.itemSelected.Icon;
		this.extractUITargetInfusionCap.text = this.itemSelected.PowerOffset.ToString() + "/" + this.itemSelected.InvTimesInfusable.ToString();
		Item item = Items.Get(Session.MyPlayerData.InfusedRuneItemID);
		int num = 0;
		for (int i = 0; i < this.itemSelected.PowerOffset; i++)
		{
			num += Infusion.GetInfusionRuneCost(i);
		}
		this.extractUICatalystName.text = "";
		this.extractUICatalystCost.text = string.Concat(new string[]
		{
			"[",
			item.RarityColor,
			"]",
			item.Name,
			"[-][000000] x",
			num.ToString()
		});
		Item item2 = new Item(this.itemSelected, 1);
		item2.PowerOffset = 0;
		item2.RecalculateStats();
		this.extractUIResultInfusionCap.text = string.Concat(new string[]
		{
			"[ad0000]",
			item2.PowerOffset.ToString(),
			"[-][000000]/",
			this.itemSelected.InvTimesInfusable.ToString(),
			"[-]"
		});
		this.extractUIResultIcon.spriteName = item2.Icon;
		this.extractUIResultPower.text = "[ad0000]" + item2.GetCombatPower().ToString() + "[-]";
		this.extractUIResultName.text = "[" + this.itemSelected.RarityColor + "]" + item2.Name;
		this.extractUIResultStats.text = Session.MyPlayerData.GetComparisonStatText(item2, this.itemSelected);
		this.extractUIGoldCost.text = (Infusion.GetExtractionGoldCost(this.itemSelected.PowerOffset, this.itemSelected.Level).ToString() ?? "");
	}

	// Token: 0x06002D43 RID: 11587 RVA: 0x0011F878 File Offset: 0x0011DA78
	public void SendInfusionRequest()
	{
		this.CloseConfirmationWindow();
		InventoryItem inventoryItem = this.itemSelected;
		if (inventoryItem != null)
		{
			Game.Instance.SendInfuseItemRequest(inventoryItem);
		}
		Session.MyPlayerData.InfusionFinished += this.MyPlayerData_InfusionFinished;
		Session.MyPlayerData.ItemUpdated += this.MyPlayerData_ItemUpdated;
	}

	// Token: 0x06002D44 RID: 11588 RVA: 0x0011F8CC File Offset: 0x0011DACC
	private void MyPlayerData_ItemUpdated(InventoryItem invItem)
	{
		if (invItem.ID == Session.MyPlayerData.InfusedRuneItemID)
		{
			this.recievedCurrency = true;
			this.recievedBothResponses();
			Session.MyPlayerData.ItemUpdated -= this.MyPlayerData_ItemUpdated;
		}
	}

	// Token: 0x06002D45 RID: 11589 RVA: 0x0011F904 File Offset: 0x0011DB04
	private void MyPlayerData_InfusionFinished(InventoryItem invItem)
	{
		this.cachedItem = invItem;
		this.recievedItem = true;
		this.WaitingUI.SetActive(false);
		Session.MyPlayerData.InfusionFinished -= this.MyPlayerData_InfusionFinished;
		this.RefreshCurrentItems();
		int displayPowerOffset = invItem.DisplayPowerOffset;
		int invTimesInfusable = invItem.InvTimesInfusable;
		AudioManager.PlaySfx("SFX_WeaponInfusion");
		if (displayPowerOffset >= invTimesInfusable)
		{
			this.SwitchToInitialSelect();
			return;
		}
		if (invItem.InvLevel != Session.MyPlayerData.EndGame)
		{
			this.TempGameObject.GetComponent<UIInventoryItem>().Item = this.cachedItem;
			this.SwitchToInfusionMain(this.TempGameObject);
			return;
		}
		this.recievedBothResponses();
	}

	// Token: 0x06002D46 RID: 11590 RVA: 0x0011F9A4 File Offset: 0x0011DBA4
	private void recievedBothResponses()
	{
		if (this.recievedItem && this.recievedCurrency)
		{
			this.recievedCurrency = false;
			this.recievedItem = false;
			this.TempGameObject.GetComponent<UIInventoryItem>().Item = this.cachedItem;
			this.SwitchToInfusionMain(this.TempGameObject);
		}
	}

	// Token: 0x06002D47 RID: 11591 RVA: 0x0011F9F4 File Offset: 0x0011DBF4
	public void SendExtractionRequest()
	{
		this.CloseConfirmationWindow();
		this.infuseUI.SetActive(false);
		this.WaitingUI.SetActive(true);
		InventoryItem inventoryItem = this.itemSelected;
		if (inventoryItem != null)
		{
			Game.Instance.SendExtractItemRequest(inventoryItem);
		}
		this.SwitchToInitialSelect();
	}

	// Token: 0x06002D48 RID: 11592 RVA: 0x0011FA3C File Offset: 0x0011DC3C
	public void ShowConfirmationWindowInfuse()
	{
		this.SetUpConfirmationWindow();
		this.confirmationText.text = "Are you sure you want to infuse this item?";
		if (this.itemSelected.Level == Session.MyPlayerData.EndGame)
		{
			this.confirmationGoldCost.gameObject.SetActive(false);
		}
		else
		{
			this.confirmationGoldCost.gameObject.SetActive(true);
			this.confirmationGoldCost.text = (Infusion.GetInfusionGoldCost(this.itemSelected.PowerOffset, this.itemSelected.Level).ToString() ?? "");
		}
		this.confirmationButtonExtract.SetActive(false);
		this.confirmationButtonInfuse.SetActive(true);
		this.confirmationItemName.text = "[" + this.itemSelected.RarityColor + "]" + this.itemSelected.Name;
		this.confirmationItemTagLine.text = this.itemSelected.GetCombatPower().ToString() + " Power";
		this.confirmationItemIcon.spriteName = this.itemSelected.Icon;
		this.confirmationButtonText.text = "Infuse";
	}

	// Token: 0x06002D49 RID: 11593 RVA: 0x0011FB68 File Offset: 0x0011DD68
	public override void OnBackClick(GameObject go)
	{
		if (this.infuseUI.activeInHierarchy)
		{
			this.RefreshCurrentItems();
			this.SwitchToInitialSelect();
			this.SwitchToItemPickerInfuse();
			return;
		}
		if (this.extractUI.activeInHierarchy)
		{
			this.RefreshCurrentItems();
			this.SwitchToInitialSelect();
			this.SwitchToItemPickerExtract();
			return;
		}
		if (this.itemPicker.activeInHierarchy)
		{
			this.RefreshCurrentItems();
			this.SwitchToInitialSelect();
			return;
		}
		base.OnBackClick(go);
	}

	// Token: 0x06002D4A RID: 11594 RVA: 0x0011FBD8 File Offset: 0x0011DDD8
	public void ShowConfirmationWindowExtract()
	{
		this.SetUpConfirmationWindow();
		this.confirmationText.text = "Are you sure you want to extract from this item?";
		this.confirmationGoldCost.text = (Infusion.GetExtractionGoldCost(this.itemSelected.PowerOffset, this.itemSelected.Level).ToString() ?? "");
		this.confirmationButtonExtract.SetActive(true);
		this.confirmationButtonInfuse.SetActive(false);
		this.confirmationItemName.text = "[" + this.itemSelected.RarityColor + "]" + this.itemSelected.Name;
		this.confirmationItemTagLine.text = this.itemSelected.GetCombatPower().ToString() + " Power";
		this.confirmationItemIcon.spriteName = this.itemSelected.Icon;
		this.confirmationButtonText.text = "Extract";
	}

	// Token: 0x06002D4B RID: 11595 RVA: 0x0011FCC8 File Offset: 0x0011DEC8
	public void CloseConfirmationWindow()
	{
		this.confirmationWindow.SetActive(false);
	}

	// Token: 0x06002D4C RID: 11596 RVA: 0x0011FCD6 File Offset: 0x0011DED6
	public void SetUpConfirmationWindow()
	{
		this.confirmationWindow.SetActive(true);
	}

	// Token: 0x06002D4D RID: 11597 RVA: 0x0011FCE4 File Offset: 0x0011DEE4
	public void RepositionTable()
	{
		this.itemListTable.Reposition();
	}

	// Token: 0x06002D4E RID: 11598 RVA: 0x0011FCF1 File Offset: 0x0011DEF1
	protected override void Init()
	{
		base.Init();
		this.Setup();
	}

	// Token: 0x06002D4F RID: 11599 RVA: 0x0011FD00 File Offset: 0x0011DF00
	protected virtual void Setup()
	{
		this.currentItems = (from x in Session.MyPlayerData.allItems[this.CurrentBank]
		where !x.IsHidden
		select x).ToList<InventoryItem>();
		this.uiInventoryItems = new List<UIInventoryItem>();
		this.inventoryItemPool = new ObjectPool<GameObject>(this.itemListTemplate, 0);
		this.itemListTemplate.SetActive(false);
		if (this.lblGold != null)
		{
			this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		}
		if (this.lblMC != null)
		{
			this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		}
		this.Refresh(true);
		AudioManager.PlaySfx("UI_Bag_Open");
	}

	// Token: 0x06002D50 RID: 11600 RVA: 0x0011FDE5 File Offset: 0x0011DFE5
	public override void Close()
	{
		base.Close();
		AudioManager.PlaySfx("UI_Bag_Close");
	}

	// Token: 0x06002D51 RID: 11601 RVA: 0x0011FDF8 File Offset: 0x0011DFF8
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

	// Token: 0x06002D52 RID: 11602 RVA: 0x0011FEBC File Offset: 0x0011E0BC
	protected void Refresh(bool shouldReset = true)
	{
		this.ClearAll();
		this.RefreshCurrentItems();
		this.itemListTable.Reposition();
		if (shouldReset)
		{
			this.itemListScroll.ResetPosition();
			return;
		}
		this.itemListScroll.InvalidateBounds();
	}

	// Token: 0x06002D53 RID: 11603 RVA: 0x0011FEF0 File Offset: 0x0011E0F0
	public void clearTable()
	{
		foreach (Transform transform in this.InventoryTable.GetChildList())
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
	}

	// Token: 0x06002D54 RID: 11604 RVA: 0x0011FF4C File Offset: 0x0011E14C
	private void RefreshCurrentItems()
	{
		if (this.CurrentBank >= 0)
		{
			this.currentItems = (from x in Session.MyPlayerData.allItems[this.CurrentBank]
			where !x.IsHidden
			select x).ToList<InventoryItem>();
			return;
		}
		this.currentItems.Clear();
		foreach (KeyValuePair<int, List<InventoryItem>> keyValuePair in Session.MyPlayerData.allItems)
		{
			if (keyValuePair.Key != 0)
			{
				this.currentItems.AddRange((from x in keyValuePair.Value
				where !x.IsHidden
				select x).ToList<InventoryItem>());
			}
		}
	}

	// Token: 0x06002D55 RID: 11605 RVA: 0x0012003C File Offset: 0x0011E23C
	protected override void Destroy()
	{
		base.Destroy();
		UIInfusion.Instance = null;
	}

	// Token: 0x06002D56 RID: 11606 RVA: 0x0012004A File Offset: 0x0011E24A
	protected override void Resume()
	{
		base.Resume();
		this.Refresh(true);
	}

	// Token: 0x04002B1F RID: 11039
	public List<InventoryItem> currentItems;

	// Token: 0x04002B20 RID: 11040
	public List<InventoryItem> displayedItems = new List<InventoryItem>();

	// Token: 0x04002B21 RID: 11041
	public GameObject itemListTemplate;

	// Token: 0x04002B22 RID: 11042
	public GameObject itemListTemplateExtract;

	// Token: 0x04002B23 RID: 11043
	public UITable itemListTable;

	// Token: 0x04002B24 RID: 11044
	public UIScrollView itemListScroll;

	// Token: 0x04002B25 RID: 11045
	private List<UIInventoryItem> uiInventoryItems;

	// Token: 0x04002B26 RID: 11046
	protected UIInventoryItem uiSelectedItem;

	// Token: 0x04002B27 RID: 11047
	private ObjectPool<GameObject> inventoryItemPool;

	// Token: 0x04002B28 RID: 11048
	private List<GameObject> EquipSlotItems = new List<GameObject>();

	// Token: 0x04002B29 RID: 11049
	public GameObject initialUI;

	// Token: 0x04002B2A RID: 11050
	public GameObject itemPicker;

	// Token: 0x04002B2B RID: 11051
	public UILabel windowTitle;

	// Token: 0x04002B2C RID: 11052
	public UIScrollView scrollView;

	// Token: 0x04002B2D RID: 11053
	public GameObject infuseUI;

	// Token: 0x04002B2E RID: 11054
	public UILabel infuseUITargetName;

	// Token: 0x04002B2F RID: 11055
	public UILabel infuseUITargetPower;

	// Token: 0x04002B30 RID: 11056
	public UISprite infuseUITargetIcon;

	// Token: 0x04002B31 RID: 11057
	public UILabel infuseUITargetInfusionCap;

	// Token: 0x04002B32 RID: 11058
	public GameObject infuseUICatalyst;

	// Token: 0x04002B33 RID: 11059
	public UILabel infuseUICatalystName;

	// Token: 0x04002B34 RID: 11060
	public UILabel infuseUICatalystCost;

	// Token: 0x04002B35 RID: 11061
	public UIButton infuseUIButton;

	// Token: 0x04002B36 RID: 11062
	public UILabel infuseUIResultName;

	// Token: 0x04002B37 RID: 11063
	public UILabel infuseUIResultPower;

	// Token: 0x04002B38 RID: 11064
	public UISprite infuseUIResultIcon;

	// Token: 0x04002B39 RID: 11065
	public UILabel infuseUIResultStats;

	// Token: 0x04002B3A RID: 11066
	public UILabel infuseUIResultInfusionCap;

	// Token: 0x04002B3B RID: 11067
	public UILabel infuseUIGoldCost;

	// Token: 0x04002B3C RID: 11068
	public GameObject extractUI;

	// Token: 0x04002B3D RID: 11069
	public UILabel extractUITargetName;

	// Token: 0x04002B3E RID: 11070
	public UILabel extractUITargetPower;

	// Token: 0x04002B3F RID: 11071
	public UISprite extractUITargetIcon;

	// Token: 0x04002B40 RID: 11072
	public UILabel extractUITargetInfusionCap;

	// Token: 0x04002B41 RID: 11073
	public UILabel extractUICatalystName;

	// Token: 0x04002B42 RID: 11074
	public UILabel extractUICatalystCost;

	// Token: 0x04002B43 RID: 11075
	public UILabel extractUICapstoneName;

	// Token: 0x04002B44 RID: 11076
	public UILabel extractUICapstoneCost;

	// Token: 0x04002B45 RID: 11077
	public GameObject extractUIButton;

	// Token: 0x04002B46 RID: 11078
	public UILabel extractUIResultName;

	// Token: 0x04002B47 RID: 11079
	public UILabel extractUIResultPower;

	// Token: 0x04002B48 RID: 11080
	public UISprite extractUIResultIcon;

	// Token: 0x04002B49 RID: 11081
	public UILabel extractUIResultStats;

	// Token: 0x04002B4A RID: 11082
	public UILabel extractUIResultInfusionCap;

	// Token: 0x04002B4B RID: 11083
	public UILabel extractUIGoldCost;

	// Token: 0x04002B4C RID: 11084
	public UITable InventoryTable;

	// Token: 0x04002B4D RID: 11085
	public GameObject grayedOut;

	// Token: 0x04002B4E RID: 11086
	public GameObject confirmationWindow;

	// Token: 0x04002B4F RID: 11087
	public UILabel confirmationText;

	// Token: 0x04002B50 RID: 11088
	public UILabel confirmationItemName;

	// Token: 0x04002B51 RID: 11089
	public UILabel confirmationItemTagLine;

	// Token: 0x04002B52 RID: 11090
	public UISprite confirmationItemIcon;

	// Token: 0x04002B53 RID: 11091
	public GameObject confirmationButtonInfuse;

	// Token: 0x04002B54 RID: 11092
	public UILabel confirmationButtonText;

	// Token: 0x04002B55 RID: 11093
	public GameObject confirmationButtonExtract;

	// Token: 0x04002B56 RID: 11094
	public UILabel confirmationButtonExtractText;

	// Token: 0x04002B57 RID: 11095
	public UILabel confirmationGoldCost;

	// Token: 0x04002B58 RID: 11096
	public GameObject WaitingUI;

	// Token: 0x04002B59 RID: 11097
	public GameObject TempGameObject;

	// Token: 0x04002B5A RID: 11098
	private InventoryItem itemSelected;

	// Token: 0x04002B5B RID: 11099
	private bool recievedCurrency;

	// Token: 0x04002B5C RID: 11100
	private bool recievedItem;

	// Token: 0x04002B5D RID: 11101
	private InventoryItem cachedItem;
}
