using System;

// Token: 0x020000EF RID: 239
public interface IDraggable : IInteractable
{
	// Token: 0x060003EF RID: 1007
	bool IsDraggable(Game.InteractableRaycastResult raycastResult);

	// Token: 0x060003F0 RID: 1008
	void OnDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult);

	// Token: 0x060003F1 RID: 1009
	bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult);

	// Token: 0x060003F2 RID: 1010
	void OnSecondTouchDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult);
}
