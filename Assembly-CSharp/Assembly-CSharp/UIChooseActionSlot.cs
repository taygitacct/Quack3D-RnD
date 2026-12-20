using System;
using Assets.Scripts.UI;
using UnityEngine;

// Token: 0x02000656 RID: 1622
public class UIChooseActionSlot : MonoBehaviour
{
	// Token: 0x06002A42 RID: 10818 RVA: 0x000F7D07 File Offset: 0x000F5F07
	private void Awake()
	{
		if (UIGame.ControlScheme == ControlScheme.HANDHELD)
		{
			this.LabelKey.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002A43 RID: 10819 RVA: 0x000F7D24 File Offset: 0x000F5F24
	private void OnEnable()
	{
		ActionSlot actionSlot = Session.MyPlayerData.CurrentActionBar.GetActionSlot(this.SlotNumber);
		InventoryItem inventoryItem = null;
		if (actionSlot != null)
		{
			inventoryItem = Session.MyPlayerData.GetItem((long)actionSlot.ReferenceID);
		}
		if (inventoryItem == null || inventoryItem.ID == 0)
		{
			this.Icon.spriteName = "aq3dui-goldbordercircle";
		}
		else
		{
			this.Icon.spriteName = inventoryItem.Icon;
		}
		this.Lock.SetActive(this.CheckLock());
		this.LabelKey.text = SettingsManager.GetHotkeyByAction(this.Action);
	}

	// Token: 0x06002A44 RID: 10820 RVA: 0x000F7DB3 File Offset: 0x000F5FB3
	private bool CheckLock()
	{
		return false;
	}

	// Token: 0x06002A45 RID: 10821 RVA: 0x000F7DB8 File Offset: 0x000F5FB8
	public void OnClick()
	{
		if (this.CheckLock())
		{
			return;
		}
		this.UIInventoryItemDetail.EquipToSlot(this.SlotNumber);
		InventoryItem item = this.UIInventoryItemDetail.GetItem();
		if (item == null)
		{
			return;
		}
		this.Icon.spriteName = item.Icon;
	}

	// Token: 0x04002801 RID: 10241
	public ActionBar.ActionSlotNumber SlotNumber;

	// Token: 0x04002802 RID: 10242
	public UIInventoryItemDetail UIInventoryItemDetail;

	// Token: 0x04002803 RID: 10243
	public UISprite Icon;

	// Token: 0x04002804 RID: 10244
	public GameObject Lock;

	// Token: 0x04002805 RID: 10245
	public InputAction Action;

	// Token: 0x04002806 RID: 10246
	public UILabel LabelKey;
}
