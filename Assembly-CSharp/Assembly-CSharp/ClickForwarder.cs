using System;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class ClickForwarder : MonoBehaviour, IClickable, IInteractable, IDraggable
{
	// Token: 0x06000162 RID: 354 RVA: 0x0000BE4D File Offset: 0x0000A04D
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return this.iaParent != null && this.iaParent.IsInteractable(raycastResult);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000BE65 File Offset: 0x0000A065
	private void Start()
	{
		if (this.clickParentGO != null)
		{
			this.iaParent = this.clickParentGO.GetComponent<IInteractable>();
		}
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0000BE86 File Offset: 0x0000A086
	public void OnClick(Vector3 hitpoint)
	{
		IClickable clickable = this.iaParent as IClickable;
		if (clickable == null)
		{
			return;
		}
		clickable.OnClick(hitpoint);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0000BE9E File Offset: 0x0000A09E
	public void OnDoubleClick()
	{
		IClickable clickable = this.iaParent as IClickable;
		if (clickable == null)
		{
			return;
		}
		clickable.OnDoubleClick();
	}

	// Token: 0x06000166 RID: 358 RVA: 0x0000BEB5 File Offset: 0x0000A0B5
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		IInteractable interactable = this.iaParent;
		if (interactable == null)
		{
			return;
		}
		interactable.OnPress(raycastResult, isPressed);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000BEC9 File Offset: 0x0000A0C9
	public void OnHover()
	{
		IInteractable interactable = this.iaParent;
		if (interactable == null)
		{
			return;
		}
		interactable.OnHover();
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0000BEDB File Offset: 0x0000A0DB
	public IInteractable.Priority GetPriority()
	{
		IInteractable interactable = this.iaParent;
		if (interactable == null)
		{
			return IInteractable.Priority.NPC;
		}
		return interactable.GetPriority();
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000BEEE File Offset: 0x0000A0EE
	public void OnDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
		IDraggable draggable = this.iaParent as IDraggable;
		if (draggable == null)
		{
			return;
		}
		draggable.OnDrag(raycastResult, prevRaycastResult);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000BF07 File Offset: 0x0000A107
	public bool IsDraggable(Game.InteractableRaycastResult raycastResult)
	{
		IDraggable draggable = this.iaParent as IDraggable;
		return draggable != null && draggable.IsDraggable(raycastResult);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000BF20 File Offset: 0x0000A120
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		IInteractable interactable = this.iaParent;
		if (interactable == null)
		{
			return;
		}
		interactable.OnSecondTouchPress(raycastResult, isPressed);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0000BF34 File Offset: 0x0000A134
	public bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult)
	{
		IDraggable draggable = this.iaParent as IDraggable;
		return draggable != null && draggable.IsSecondTouchDraggable(raycastResult);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000BF4D File Offset: 0x0000A14D
	public void OnSecondTouchDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
		IDraggable draggable = this.iaParent as IDraggable;
		if (draggable == null)
		{
			return;
		}
		draggable.OnSecondTouchDrag(raycastResult, prevRaycastResult);
	}

	// Token: 0x04000131 RID: 305
	public IInteractable iaParent;

	// Token: 0x04000132 RID: 306
	public GameObject clickParentGO;
}
