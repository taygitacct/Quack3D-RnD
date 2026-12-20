using System;

// Token: 0x020000F0 RID: 240
public interface IInteractable
{
	// Token: 0x060003F3 RID: 1011
	void OnHover();

	// Token: 0x060003F4 RID: 1012
	bool IsInteractable(Game.InteractableRaycastResult raycastResult);

	// Token: 0x060003F5 RID: 1013
	IInteractable.Priority GetPriority();

	// Token: 0x060003F6 RID: 1014
	void OnPress(Game.InteractableRaycastResult raycastResult, bool isPressed);

	// Token: 0x060003F7 RID: 1015
	void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed);

	// Token: 0x02000911 RID: 2321
	public enum Priority
	{
		// Token: 0x04003BF4 RID: 15348
		Player,
		// Token: 0x04003BF5 RID: 15349
		NPC,
		// Token: 0x04003BF6 RID: 15350
		Default = 1,
		// Token: 0x04003BF7 RID: 15351
		Apop = 1,
		// Token: 0x04003BF8 RID: 15352
		Gizmo = 3
	}
}
