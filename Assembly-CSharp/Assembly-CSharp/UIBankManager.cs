using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020005BD RID: 1469
public class UIBankManager : UIStackingWindow
{
	// Token: 0x17000453 RID: 1107
	// (get) Token: 0x0600249B RID: 9371 RVA: 0x000D6D43 File Offset: 0x000D4F43
	// (set) Token: 0x0600249C RID: 9372 RVA: 0x000D6D4A File Offset: 0x000D4F4A
	public static UIBankManager Instance { get; private set; }

	// Token: 0x0600249D RID: 9373 RVA: 0x000D6D52 File Offset: 0x000D4F52
	private void Awake()
	{
		UIBankManager.Instance = this;
	}

	// Token: 0x0600249E RID: 9374 RVA: 0x000D6D5A File Offset: 0x000D4F5A
	private void Start()
	{
		this.InventoryTotalSize = Session.MyPlayerData.BagSlots;
		this.BankTotalSize = Session.MyPlayerData.BankSlots;
		this.LoadInitialData();
	}

	// Token: 0x0600249F RID: 9375 RVA: 0x000D6D84 File Offset: 0x000D4F84
	private void OnEnable()
	{
		UIBankInventory bank = this.Bank;
		bank.onRefreshItems = (Action<List<int>>)Delegate.Combine(bank.onRefreshItems, new Action<List<int>>(this.OnBankRefreshItems));
		BankTabGroup bankGroup = this.BankGroup;
		bankGroup.SelectTabAction = (Action<int>)Delegate.Combine(bankGroup.SelectTabAction, new Action<int>(this.ChangeBank));
		Session.MyPlayerData.BankLoaded += this.BankLoaded;
		Session.MyPlayerData.BankCountUpdated += this.BankAdded;
		Session.MyPlayerData.AllBanksLoaded += this.AllBanksLoaded;
		Session.MyPlayerData.ItemTransferred += this.ItemTransferred;
	}

	// Token: 0x060024A0 RID: 9376 RVA: 0x000D6E38 File Offset: 0x000D5038
	private void OnDisable()
	{
		BankTabGroup bankGroup = this.BankGroup;
		bankGroup.SelectTabAction = (Action<int>)Delegate.Remove(bankGroup.SelectTabAction, new Action<int>(this.ChangeBank));
		UIBankInventory bank = this.Bank;
		bank.onRefreshItems = (Action<List<int>>)Delegate.Remove(bank.onRefreshItems, new Action<List<int>>(this.OnBankRefreshItems));
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.BankLoaded -= this.BankLoaded;
			Session.MyPlayerData.BankCountUpdated -= this.BankAdded;
			Session.MyPlayerData.AllBanksLoaded -= this.AllBanksLoaded;
			Session.MyPlayerData.ItemTransferred -= this.ItemTransferred;
		}
	}

	// Token: 0x060024A1 RID: 9377 RVA: 0x000D6EF2 File Offset: 0x000D50F2
	private void OnBankRefreshItems(List<int> itemCounts)
	{
		this.inventoryTabs.RefreshCategoryCounts(itemCounts, null);
	}

	// Token: 0x060024A2 RID: 9378 RVA: 0x000D6F01 File Offset: 0x000D5101
	public void DeselectAll()
	{
		this.Inventory.DeselectAll();
		this.Bank.DeselectAll();
	}

	// Token: 0x060024A3 RID: 9379 RVA: 0x000D6F19 File Offset: 0x000D5119
	public void BankDataRequest(int bankId)
	{
		AEC.getInstance().sendRequest(new RequestBankItems(bankId));
	}

	// Token: 0x060024A4 RID: 9380 RVA: 0x000D6F2B File Offset: 0x000D512B
	public void AllBanksDataRequest(List<int> haveToDownload)
	{
		AEC.getInstance().sendRequest(new RequestAllBankItems(haveToDownload));
	}

	// Token: 0x060024A5 RID: 9381 RVA: 0x000D6F3D File Offset: 0x000D513D
	public void BankLoaded(int bankID, List<InventoryItem> items)
	{
		this.Bank.Load(bankID);
	}

	// Token: 0x060024A6 RID: 9382 RVA: 0x000D6F4B File Offset: 0x000D514B
	public void AllBanksLoaded(Dictionary<int, List<InventoryItem>> banks)
	{
		this.Bank.AllBanksLoaded();
	}

	// Token: 0x060024A7 RID: 9383 RVA: 0x000D6F58 File Offset: 0x000D5158
	public void BankAdded(int count)
	{
		Session.MyPlayerData.LoadedBanks.Add(count);
		Session.MyPlayerData.allItems[count] = new List<InventoryItem>();
		this.ChangeBank(count);
		this.BankGroup.Init(count, count, true);
		MessageBox.Show("New Bank Vault", "Congratulations! A new Bank Vault has been added to your account.", null);
	}

	// Token: 0x060024A8 RID: 9384 RVA: 0x000D6FB0 File Offset: 0x000D51B0
	private void LoadInitialData()
	{
		this.inventoryTabs.Init(null, null);
		this.Inventory.inventoryTabs = this.inventoryTabs;
		this.Bank.inventoryTabs = this.inventoryTabs;
		this.Inventory.Load(0);
		this.BankCost = Session.MyPlayerData.BankVaultCost;
		this.BankGroup.Init(Session.MyPlayerData.CurrentBankVault, 1, false);
		if (Session.MyPlayerData.CurrentBankVault > 0)
		{
			if (!Session.MyPlayerData.LoadedBanks.Contains(1))
			{
				this.BankDataRequest(1);
				return;
			}
			this.Bank.Load(1);
		}
		this.Inventory.Refresh(true);
		this.Bank.Refresh(true);
	}

	// Token: 0x060024A9 RID: 9385 RVA: 0x000D706C File Offset: 0x000D526C
	private void ItemTransferred(long charItemID, int fromBankID, int toBankID, InventoryItem item)
	{
		this.inventoryTabs.SetSortType(UIInventory.SortType.MostRecentlyAdded);
		if (this.Inventory.CurrentBank == fromBankID || this.Inventory.CurrentBank == -1)
		{
			this.Inventory.DeselectAll();
			this.Bank.SetSelectedInventoryItem(item);
			this.Inventory.Refresh(false);
			this.Bank.Refresh(true);
			return;
		}
		this.Bank.DeselectAll();
		this.Inventory.SetSelectedInventoryItem(item);
		this.Inventory.Refresh(true);
		this.Bank.Refresh(false);
	}

	// Token: 0x060024AA RID: 9386 RVA: 0x000D7104 File Offset: 0x000D5304
	public static void Show()
	{
		if (UIBankManager.Instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("BankSystem"), UIManager.Instance.transform);
			gameObject.name = "BankSystem";
			UIBankManager.Instance = gameObject.GetComponent<UIBankManager>();
			UIBankManager.Instance.Init();
		}
	}

	// Token: 0x060024AB RID: 9387 RVA: 0x000D7156 File Offset: 0x000D5356
	private void ChangeBank(int bankid)
	{
		if (Session.MyPlayerData.LoadedBanks.Contains(bankid))
		{
			this.Bank.Load(bankid);
			return;
		}
		this.BankDataRequest(bankid);
	}

	// Token: 0x060024AC RID: 9388 RVA: 0x000D7180 File Offset: 0x000D5380
	public void GetAllBankData()
	{
		List<int> list = new List<int>();
		for (int i = 1; i <= Session.MyPlayerData.CurrentBankVault; i++)
		{
			if (!Session.MyPlayerData.LoadedBanks.Contains(i))
			{
				list.Add(i);
			}
		}
		this.AllBanksDataRequest(list);
	}

	// Token: 0x060024AD RID: 9389 RVA: 0x000D71C8 File Offset: 0x000D53C8
	public void BankToInv()
	{
		InventoryItem selectedItem = this.Bank.selectedItem;
		if (selectedItem != null)
		{
			this.TransferItem(selectedItem.BankID, 0, selectedItem);
		}
	}

	// Token: 0x060024AE RID: 9390 RVA: 0x000D71F4 File Offset: 0x000D53F4
	public void InvToBank()
	{
		InventoryItem selectedItem = this.Inventory.selectedItem;
		if (selectedItem != null)
		{
			this.TransferItem(0, this.Bank.CurrentBank, selectedItem);
		}
	}

	// Token: 0x060024AF RID: 9391 RVA: 0x000D7224 File Offset: 0x000D5424
	private void TransferItem(int fromID, int toID, InventoryItem item)
	{
		if (item.IsEquipped)
		{
			Notification.ShowText("Item is currently equipped", 3f);
			return;
		}
		if (toID == -1)
		{
			Notification.ShowText("Cannot transfer into bank while viewing all vaults", 3f);
			return;
		}
		int num = (from x in Session.MyPlayerData.allItems[toID]
		where x.ID == item.ID && item.MaxStack > 1
		select x).ToArray<InventoryItem>().Sum((InventoryItem x) => item.MaxStack - x.Qty);
		bool flag = Session.MyPlayerData.CountItemsInBank(toID) >= ((toID == 0) ? Session.MyPlayerData.BagSlots : Session.MyPlayerData.BankSlots);
		InventoryItem inventoryItem = Session.MyPlayerData.allItems[toID].Find((InventoryItem x) => x.ID == item.ID && item.MaxStack > 1);
		if (num == 0 && flag)
		{
			Notification.ShowText((toID == 0) ? "Inventory is full" : "Bank Vault is full", 3f);
			return;
		}
		if (inventoryItem == null && toID > 0 && Session.MyPlayerData.allItems[toID].Count >= Session.MyPlayerData.BankSlots)
		{
			Notification.ShowText("Bank Vault is full", 3f);
			return;
		}
		if (item.IsNontransferable)
		{
			Notification.ShowText("Item is non-transferable", 3f);
			return;
		}
		AEC.getInstance().sendRequest(new RequestItemTransfer(item.CharItemID, fromID, toID));
	}

	// Token: 0x060024B0 RID: 9392 RVA: 0x000D7384 File Offset: 0x000D5584
	public void PurchaseAdditionalSlot()
	{
		if (Session.MyPlayerData.MC >= this.BankCost)
		{
			ConfirmationSpend.Show("Buy Bank Vault", "Would you like to purchase another bank vault?", "gems", this.BankCost, "Buy", delegate(bool confirm)
			{
				if (confirm)
				{
					AEC.getInstance().sendRequest(new RequestBankPurchase());
				}
			}, false);
			return;
		}
		Confirmation.Show("Buy Bank Vault", "Purchase another bank vault for " + this.BankCost.ToString() + " Dragon Crystals? You do not have enough Dragon Crystals, would you like to get more now?", "Yes", "Cancel", delegate(bool confirm)
		{
			if (confirm)
			{
				UIIAPStore.Show(false);
			}
		}, false, true, false);
	}

	// Token: 0x040022CC RID: 8908
	public UIBankInventory Inventory;

	// Token: 0x040022CD RID: 8909
	public UIBankInventory Bank;

	// Token: 0x040022CE RID: 8910
	public BankTabGroup BankGroup;

	// Token: 0x040022CF RID: 8911
	public int InventoryTotalSize;

	// Token: 0x040022D0 RID: 8912
	public int BankTotalSize;

	// Token: 0x040022D1 RID: 8913
	public int BankCost;

	// Token: 0x040022D2 RID: 8914
	public UIInventoryTabs inventoryTabs;

	// Token: 0x040022D3 RID: 8915
	public Action<int, int> SelectItemAction;
}
