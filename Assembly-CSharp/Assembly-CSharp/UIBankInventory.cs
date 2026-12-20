using System;
using System.Linq;
using UnityEngine;

// Token: 0x020005BC RID: 1468
public class UIBankInventory : UIInventory
{
	// Token: 0x17000452 RID: 1106
	// (get) Token: 0x0600248F RID: 9359 RVA: 0x000D6A4E File Offset: 0x000D4C4E
	public InventoryItem selectedItem
	{
		get
		{
			return this.selectedItems.FirstOrDefault<InventoryItem>();
		}
	}

	// Token: 0x06002490 RID: 9360 RVA: 0x000D6A5B File Offset: 0x000D4C5B
	public void Load(int bankID)
	{
		base.CurrentBank = bankID;
		if (!this.isSetup)
		{
			this.isSetup = true;
			this.Setup();
			return;
		}
		base.Refresh(true);
	}

	// Token: 0x06002491 RID: 9361 RVA: 0x000D6A81 File Offset: 0x000D4C81
	public void AllBanksLoaded()
	{
		base.Refresh(true);
	}

	// Token: 0x06002492 RID: 9362 RVA: 0x000D6A8A File Offset: 0x000D4C8A
	protected override void SetSelectedItem(UIInventoryItem selectedItem)
	{
		base.SetSelectedItem(selectedItem);
		this.DeleteButton.normalSprite = (selectedItem.Item.IsLootBoxItem ? "Shard-Recycle" : "Icon_Trash");
	}

	// Token: 0x06002493 RID: 9363 RVA: 0x000D6AB7 File Offset: 0x000D4CB7
	public void SetSelectedInventoryItem(InventoryItem selectedItem)
	{
		this.selectedItems.Clear();
		this.selectedItems.Add(selectedItem);
	}

	// Token: 0x06002494 RID: 9364 RVA: 0x000D6AD0 File Offset: 0x000D4CD0
	protected override void OnEnable()
	{
		base.OnEnable();
		UIEventListener uieventListener = UIEventListener.Get(this.DeleteButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBtnDeleteClick));
	}

	// Token: 0x06002495 RID: 9365 RVA: 0x000D6B09 File Offset: 0x000D4D09
	protected override void OnDisable()
	{
		base.OnDisable();
		UIEventListener uieventListener = UIEventListener.Get(this.DeleteButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBtnDeleteClick));
	}

	// Token: 0x06002496 RID: 9366 RVA: 0x000D6B44 File Offset: 0x000D4D44
	private void OnBtnDeleteClick(GameObject go)
	{
		if (this.selectedItem == null)
		{
			return;
		}
		if (this.selectedItem.IsEquipped)
		{
			Notification.ShowText("Item is currently equipped.", 3f);
			return;
		}
		if (!this.selectedItem.IsRemovable)
		{
			Notification.ShowText("Item cannot be deleted.", 3f);
			return;
		}
		if (this.selectedItem.IsLootBoxItem)
		{
			Confirmation.Show("Confirm", string.Concat(new string[]
			{
				"Convert [",
				this.selectedItem.RarityColor,
				"]'",
				this.selectedItem.Name,
				"'[-] into ",
				Item.GetLootBoxItemTokenSellPrice(this.selectedItem.Rarity).ToString(),
				" Treasure Shards?"
			}), new Action<bool>(this.ConfirmationDust), false, true, false);
			return;
		}
		if (this.selectedItem.Qty > 1)
		{
			Confirmation.Show("Confirm", string.Concat(new string[]
			{
				"Delete [",
				this.selectedItem.RarityColor,
				"]'",
				this.selectedItem.Name,
				" x",
				this.selectedItem.Qty.ToString(),
				"'[-]?"
			}), new Action<bool>(this.ConfirmationCallback), false, true, false);
			return;
		}
		Confirmation.Show("Confirm", string.Concat(new string[]
		{
			"Delete [",
			this.selectedItem.RarityColor,
			"]'",
			this.selectedItem.Name,
			"'[-]?"
		}), new Action<bool>(this.ConfirmationCallback), false, true, false);
	}

	// Token: 0x06002497 RID: 9367 RVA: 0x000D6CF7 File Offset: 0x000D4EF7
	private void ConfirmationCallback(bool confirm)
	{
		if (confirm)
		{
			Game.Instance.SendItemRemoveRequest(this.selectedItem.CharItemID);
		}
	}

	// Token: 0x06002498 RID: 9368 RVA: 0x000D6D11 File Offset: 0x000D4F11
	private void ConfirmationDust(bool confirm)
	{
		if (confirm)
		{
			Game.Instance.SendItemDustRequest(this.selectedItem.CharItemID);
		}
	}

	// Token: 0x06002499 RID: 9369 RVA: 0x000D6D2B File Offset: 0x000D4F2B
	public void ToggleGlobalSearch()
	{
		base.CurrentBank = -1;
		base.Refresh(true);
	}

	// Token: 0x040022C9 RID: 8905
	public UIButton DeleteButton;

	// Token: 0x040022CA RID: 8906
	private bool isSetup;
}
