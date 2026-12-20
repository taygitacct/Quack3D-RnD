using System;
using UnityEngine;

// Token: 0x02000370 RID: 880
public class ScaleGizmoHandle : GizmoHandle, IDraggable, IInteractable, IClickable
{
	// Token: 0x06001D96 RID: 7574 RVA: 0x000B9364 File Offset: 0x000B7564
	public Vector3 GetNewTargetGlobalScale(Transform target)
	{
		if (!this.initialized)
		{
			this.startScale = target.localScale;
			this.initialized = true;
		}
		return this.startScale + this.startScale * this.scaleAmount;
	}

	// Token: 0x06001D97 RID: 7575 RVA: 0x000B93A0 File Offset: 0x000B75A0
	public Vector3 GetNewTargetLocalScale(Transform target)
	{
		if (!this.initialized)
		{
			this.startScale = target.localScale;
			this.initialized = true;
		}
		return this.startScale + target.InverseTransformDirection(base.transform.forward * this.scaleAmount);
	}

	// Token: 0x06001D98 RID: 7576 RVA: 0x000B93F0 File Offset: 0x000B75F0
	public void OnDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
		Vector2 b = Game.Instance.cam.WorldToScreenPoint(this.hitPos);
		Vector2 normalized = (Game.Instance.cam.WorldToScreenPoint(this.hitPos + this.forward) - b).normalized;
		Vector2 lhs = raycastResult.ScreenPos - prevRaycastResult.ScreenPos;
		this.scaleAmount += Vector2.Dot(lhs, normalized) * 0.003f;
		Action<ScaleGizmoHandle> action = this.onUpdate;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x06001D99 RID: 7577 RVA: 0x000B9489 File Offset: 0x000B7689
	protected override void OnUpdate()
	{
	}

	// Token: 0x06001D9A RID: 7578 RVA: 0x000B948B File Offset: 0x000B768B
	public void OnClick(Vector3 hitpoint)
	{
	}

	// Token: 0x06001D9B RID: 7579 RVA: 0x000B948D File Offset: 0x000B768D
	public void OnDoubleClick()
	{
	}

	// Token: 0x06001D9C RID: 7580 RVA: 0x000B9490 File Offset: 0x000B7690
	public override void OnPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		if (isPressed)
		{
			this.forward = base.transform.forward;
			this.hitPos = raycastResult.Hit.point;
			this.initialized = false;
			this.scaleAmount = 0f;
		}
		base.OnPress(raycastResult, isPressed);
	}

	// Token: 0x06001D9D RID: 7581 RVA: 0x000B94DF File Offset: 0x000B76DF
	public bool IsDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x000B94E2 File Offset: 0x000B76E2
	public bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return false;
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x000B94E5 File Offset: 0x000B76E5
	public void OnSecondTouchDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
	}

	// Token: 0x040016F6 RID: 5878
	private bool initialized;

	// Token: 0x040016F7 RID: 5879
	private Vector3 startScale;

	// Token: 0x040016F8 RID: 5880
	private float scaleAmount;

	// Token: 0x040016F9 RID: 5881
	private Vector3 forward;

	// Token: 0x040016FA RID: 5882
	private Vector3 hitPos;

	// Token: 0x040016FB RID: 5883
	public Action<ScaleGizmoHandle> onUpdate;

	// Token: 0x040016FC RID: 5884
	private const float SCALE_SPEED = 0.003f;
}
