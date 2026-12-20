using System;
using Assets.Scripts.UI;
using UnityEngine;

// Token: 0x0200065E RID: 1630
public abstract class UICustomActionButton : UIActionButton
{
	// Token: 0x1700049B RID: 1179
	// (get) Token: 0x06002A6E RID: 10862 RVA: 0x000F9218 File Offset: 0x000F7418
	public ActionBar.ActionSlotNumber SlotNumber
	{
		get
		{
			switch (this.Action)
			{
			case InputAction.ActionSlot1:
				return ActionBar.ActionSlotNumber.Slot1;
			case InputAction.ActionSlot2:
				return ActionBar.ActionSlotNumber.Slot2;
			case InputAction.ActionSlot3:
				return ActionBar.ActionSlotNumber.Slot3;
			case InputAction.ActionSlot4:
				return ActionBar.ActionSlotNumber.Slot4;
			case InputAction.ActionSlot5:
				return ActionBar.ActionSlotNumber.Slot5;
			default:
				return ActionBar.ActionSlotNumber.Slot1;
			}
		}
	}

	// Token: 0x06002A6F RID: 10863
	protected abstract void OpenSelectMenu();

	// Token: 0x06002A70 RID: 10864 RVA: 0x000F9256 File Offset: 0x000F7456
	protected override void Start()
	{
		base.Start();
		this.SwapGlow.gameObject.SetActive(false);
		this.SwapIcon.gameObject.SetActive(false);
	}

	// Token: 0x06002A71 RID: 10865 RVA: 0x000F9280 File Offset: 0x000F7480
	public override void OnClick()
	{
		if (this.TrySelectMenu())
		{
			return;
		}
		base.OnClick();
	}

	// Token: 0x06002A72 RID: 10866 RVA: 0x000F9294 File Offset: 0x000F7494
	public void ChangeSwapState(bool isSwapActive, bool showSwapIcon = true)
	{
		if (this.IsLocked())
		{
			return;
		}
		this.isSwapActive = isSwapActive;
		this.SwapIcon.gameObject.SetActive(isSwapActive && showSwapIcon);
		this.SwapGlow.gameObject.SetActive(isSwapActive);
		if (isSwapActive)
		{
			UITweener[] components = this.SwapGlow.gameObject.GetComponents<UITweener>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].ResetToBeginning();
			}
		}
	}

	// Token: 0x06002A73 RID: 10867 RVA: 0x000F92FF File Offset: 0x000F74FF
	private bool TrySelectMenu()
	{
		if (this.IsLocked())
		{
			return false;
		}
		if (!UIGame.Instance.ActionBar.IsSwapActive && UICamera.currentTouchID != -2 && this.IsAssigned)
		{
			return false;
		}
		this.OpenSelectMenu();
		return true;
	}

	// Token: 0x06002A74 RID: 10868 RVA: 0x000F9336 File Offset: 0x000F7536
	protected override void UpdateLock()
	{
		base.UpdateLock();
		if (this.IsLocked())
		{
			this.ShowEmpty();
			this.EmptyIcon.gameObject.SetActive(false);
		}
	}

	// Token: 0x06002A75 RID: 10869 RVA: 0x000F935D File Offset: 0x000F755D
	protected override void ShowEmpty()
	{
		base.ShowEmpty();
		base.spellT = null;
		this.EmptyIcon.gameObject.SetActive(true);
	}

	// Token: 0x0400284B RID: 10315
	public UISprite EmptyIcon;

	// Token: 0x0400284C RID: 10316
	public UISprite SwapGlow;

	// Token: 0x0400284D RID: 10317
	public UISprite SwapIcon;

	// Token: 0x0400284E RID: 10318
	private bool isSwapActive;

	// Token: 0x0400284F RID: 10319
	public Animation anim;
}
