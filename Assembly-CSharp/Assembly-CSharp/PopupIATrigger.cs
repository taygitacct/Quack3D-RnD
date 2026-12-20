using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020001A9 RID: 425
public class PopupIATrigger : MonoBehaviour, IClickable, IInteractable
{
	// Token: 0x06000715 RID: 1813 RVA: 0x00022F30 File Offset: 0x00021130
	public void OnClick(Vector3 hitpoint)
	{
		this.IA.Trigger(true);
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x00022F3E File Offset: 0x0002113E
	public void OnDoubleClick()
	{
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x00022F40 File Offset: 0x00021140
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x00022F4D File Offset: 0x0002114D
	private void Start()
	{
		base.gameObject.SetActive(this.IA.IsActive);
		this.IA.ActiveUpdated += this.OnMachineActiveUpdated;
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x00022F7C File Offset: 0x0002117C
	private void OnMachineActiveUpdated(bool active)
	{
		base.gameObject.SetActive(this.IA.IsActive);
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x00022F94 File Offset: 0x00021194
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00022F98 File Offset: 0x00021198
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return this.IA.IsActive && !raycastResult.IsOccluded && raycastResult.Hit.distance <= Game.Instance.GetMaxClickDistance();
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x00022FDB File Offset: 0x000211DB
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x00022FDE File Offset: 0x000211DE
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x040005E8 RID: 1512
	public InteractiveObject IA;
}
