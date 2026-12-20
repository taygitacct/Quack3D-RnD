using System;
using Assets.Scripts.UI;
using StatCurves;

// Token: 0x0200065F RID: 1631
public class UICustomActionItem : UICustomActionButton
{
	// Token: 0x06002A77 RID: 10871 RVA: 0x000F9385 File Offset: 0x000F7585
	protected override void Start()
	{
		base.Start();
		this.UpdateLock();
		this.SprCooldown.gameObject.SetActive(false);
	}

	// Token: 0x06002A78 RID: 10872 RVA: 0x000F93A4 File Offset: 0x000F75A4
	protected override void OnEnable()
	{
		base.OnEnable();
		Session.MyPlayerData.ItemUpdated += this.OnItemUpdated;
		Session.MyPlayerData.ItemRemoved += this.OnItemRemoved;
		Entities.Instance.me.LevelUpdated += this.OnLevelUpdated;
		MyPlayerData myPlayerData = Session.MyPlayerData;
		myPlayerData.ActionSlotUpdated = (Action<ActionSlot>)Delegate.Combine(myPlayerData.ActionSlotUpdated, new Action<ActionSlot>(this.OnActionSlotUpdated));
		MyPlayerData myPlayerData2 = Session.MyPlayerData;
		myPlayerData2.RefreshCustomActions = (Action)Delegate.Combine(myPlayerData2.RefreshCustomActions, new Action(this.OnRefreshCustomActions));
	}

	// Token: 0x06002A79 RID: 10873 RVA: 0x000F944C File Offset: 0x000F764C
	protected override void OnDisable()
	{
		base.OnDisable();
		Session.MyPlayerData.ItemUpdated -= this.OnItemUpdated;
		Session.MyPlayerData.ItemRemoved -= this.OnItemRemoved;
		Entities.Instance.me.LevelUpdated -= this.OnLevelUpdated;
		MyPlayerData myPlayerData = Session.MyPlayerData;
		myPlayerData.ActionSlotUpdated = (Action<ActionSlot>)Delegate.Remove(myPlayerData.ActionSlotUpdated, new Action<ActionSlot>(this.OnActionSlotUpdated));
		MyPlayerData myPlayerData2 = Session.MyPlayerData;
		myPlayerData2.RefreshCustomActions = (Action)Delegate.Remove(myPlayerData2.RefreshCustomActions, new Action(this.OnRefreshCustomActions));
	}

	// Token: 0x06002A7A RID: 10874 RVA: 0x000F94F4 File Offset: 0x000F76F4
	public void OnRefreshCustomActions()
	{
		ActionSlot actionSlot = Session.MyPlayerData.CurrentActionBar.GetActionSlot(base.SlotNumber);
		if (actionSlot != null)
		{
			this.OnActionSlotUpdated(actionSlot);
			return;
		}
		this.ShowEmpty();
	}

	// Token: 0x06002A7B RID: 10875 RVA: 0x000F9528 File Offset: 0x000F7728
	public void OnActionSlotUpdated(ActionSlot slot)
	{
		if (slot.SlotNumber != base.SlotNumber)
		{
			return;
		}
		if (slot.SlotType != ActionBar.ActionSlotType.CharItemID)
		{
			if (slot.SlotType == ActionBar.ActionSlotType.SpellID)
			{
				if (slot.ReferenceID == 0)
				{
					this.ShowEmpty();
					return;
				}
				this.UpdateItem(null, base.SlotNumber);
				base.UpdateSpell(slot.GetSpellID(), true);
				this.EmptyIcon.gameObject.SetActive(false);
			}
			return;
		}
		InventoryItem item = Session.MyPlayerData.GetItem((long)slot.ReferenceID);
		if (item == null)
		{
			this.ShowEmpty();
			return;
		}
		this.UpdateItem(item, base.SlotNumber);
	}

	// Token: 0x06002A7C RID: 10876 RVA: 0x000F95B9 File Offset: 0x000F77B9
	public override void Refresh()
	{
	}

	// Token: 0x06002A7D RID: 10877 RVA: 0x000F95BC File Offset: 0x000F77BC
	public void UpdateItem(InventoryItem item, ActionBar.ActionSlotNumber slotNumber)
	{
		if (slotNumber != base.SlotNumber)
		{
			return;
		}
		if (item == null)
		{
			this.ShowEmpty();
			return;
		}
		base.item = item;
		if (item.SpellID > 0)
		{
			base.UpdateSpell(item.SpellID, false);
		}
		else
		{
			base.spellT = null;
		}
		this.Icon.spriteName = item.Icon;
		this.EmptyIcon.gameObject.SetActive(false);
		this.Quantity.text = item.Qty.ToString();
		this.Quantity.gameObject.SetActive(item.Type == ItemType.Consumable);
	}

	// Token: 0x06002A7E RID: 10878 RVA: 0x000F9655 File Offset: 0x000F7855
	private void OnLevelUpdated()
	{
		this.CheckForUnlock();
	}

	// Token: 0x06002A7F RID: 10879 RVA: 0x000F9660 File Offset: 0x000F7860
	private void OnItemUpdated(InventoryItem updatedItem)
	{
		Item item = base.item as Item;
		if (item == null)
		{
			return;
		}
		if (updatedItem.ID == item.ID && this.Quantity.gameObject.activeSelf)
		{
			this.Quantity.text = updatedItem.Qty.ToString();
		}
	}

	// Token: 0x06002A80 RID: 10880 RVA: 0x000F96B4 File Offset: 0x000F78B4
	private void OnItemRemoved(InventoryItem removedItem)
	{
		Item item = base.item as Item;
		if (item == null)
		{
			return;
		}
		if (removedItem.ID == item.ID)
		{
			this.UpdateItem(null, base.SlotNumber);
		}
	}

	// Token: 0x06002A81 RID: 10881 RVA: 0x000F96EC File Offset: 0x000F78EC
	protected override string GetTooltip()
	{
		if (base.item == null)
		{
			return "";
		}
		return base.item.ToolTipText;
	}

	// Token: 0x06002A82 RID: 10882 RVA: 0x000F9707 File Offset: 0x000F7907
	protected override void UpdateLock()
	{
		base.UpdateLock();
		this.IsLocked();
	}

	// Token: 0x06002A83 RID: 10883 RVA: 0x000F9716 File Offset: 0x000F7916
	protected override void ShowEmpty()
	{
		base.ShowEmpty();
		base.item = null;
		this.Quantity.gameObject.SetActive(false);
		this.SprCooldown.gameObject.SetActive(false);
	}

	// Token: 0x06002A84 RID: 10884 RVA: 0x000F9747 File Offset: 0x000F7947
	protected override void OpenSelectMenu()
	{
		if (this.IsLocked())
		{
			return;
		}
		UICustomActionSelection.Load(base.SlotNumber);
	}

	// Token: 0x06002A85 RID: 10885 RVA: 0x000F975D File Offset: 0x000F795D
	protected override bool IsLocked()
	{
		return false;
	}

	// Token: 0x1700049C RID: 1180
	// (get) Token: 0x06002A86 RID: 10886 RVA: 0x000F9760 File Offset: 0x000F7960
	public override bool IsAssigned
	{
		get
		{
			return base.item != null || base.spellT != null;
		}
	}

	// Token: 0x04002850 RID: 10320
	public UILabel Quantity;
}
