using System;
using UnityEngine;

// Token: 0x0200036F RID: 879
public class RotationGizmoHandle : GizmoHandle, IDraggable, IInteractable
{
	// Token: 0x06001D8E RID: 7566 RVA: 0x000B91BC File Offset: 0x000B73BC
	public void OnDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
		Vector2 b = Game.Instance.cam.WorldToScreenPoint(this.hitPos);
		Vector2 normalized = (Game.Instance.cam.WorldToScreenPoint(this.hitPos + this.tangent) - b).normalized;
		Vector2 lhs = raycastResult.ScreenPos - prevRaycastResult.ScreenPos;
		float num = Vector2.Dot(lhs, normalized) * 0.3f;
		num -= num * this.inertia;
		this.inertia -= 0.03f * lhs.magnitude;
		if (this.inertia < 0f)
		{
			this.inertia = 0f;
		}
		Action<float> action = this.onUpdate;
		if (action == null)
		{
			return;
		}
		action(num);
	}

	// Token: 0x06001D8F RID: 7567 RVA: 0x000B9287 File Offset: 0x000B7487
	protected override void OnUpdate()
	{
	}

	// Token: 0x06001D90 RID: 7568 RVA: 0x000B928C File Offset: 0x000B748C
	public override void OnPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		if (isPressed)
		{
			this.inertia = 1f;
			Vector3 rhs = raycastResult.Hit.point - base.transform.position;
			Vector3 forward = base.transform.forward;
			this.tangent = Vector3.Cross(forward, rhs).normalized;
			this.hitPos = raycastResult.Hit.point;
		}
		base.OnPress(raycastResult, isPressed);
	}

	// Token: 0x06001D91 RID: 7569 RVA: 0x000B9304 File Offset: 0x000B7504
	public override bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return base.IsInteractable(raycastResult) && Vector3.Dot(raycastResult.Hit.point - base.transform.position, base.transform.up) >= 0f;
	}

	// Token: 0x06001D92 RID: 7570 RVA: 0x000B9354 File Offset: 0x000B7554
	public bool IsDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06001D93 RID: 7571 RVA: 0x000B9357 File Offset: 0x000B7557
	public bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return false;
	}

	// Token: 0x06001D94 RID: 7572 RVA: 0x000B935A File Offset: 0x000B755A
	public void OnSecondTouchDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
	}

	// Token: 0x040016F1 RID: 5873
	private Vector3 tangent;

	// Token: 0x040016F2 RID: 5874
	private Vector3 hitPos;

	// Token: 0x040016F3 RID: 5875
	public Action<float> onUpdate;

	// Token: 0x040016F4 RID: 5876
	private const float ROTATION_SPEED = 0.3f;

	// Token: 0x040016F5 RID: 5877
	private float inertia;
}
