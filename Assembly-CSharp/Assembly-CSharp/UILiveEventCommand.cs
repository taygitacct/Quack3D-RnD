using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020003AC RID: 940
public class UILiveEventCommand : MonoBehaviour, IClickable, IInteractable, IDraggable
{
	// Token: 0x06001EDD RID: 7901 RVA: 0x000BE1DA File Offset: 0x000BC3DA
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x06001EDE RID: 7902 RVA: 0x000BE1DD File Offset: 0x000BC3DD
	public bool IsDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return !(base.GetComponent<GizmoWrapper>() != null & Gizmo.isArrowsShowing);
	}

	// Token: 0x06001EDF RID: 7903 RVA: 0x000BE1F8 File Offset: 0x000BC3F8
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !raycastResult.IsOccluded && raycastResult.Hit.distance <= 100f;
	}

	// Token: 0x06001EE0 RID: 7904 RVA: 0x000BE227 File Offset: 0x000BC427
	public bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06001EE1 RID: 7905 RVA: 0x000BE22A File Offset: 0x000BC42A
	public void OnClick(Vector3 hitpoint)
	{
		this.clickOffset = hitpoint - base.transform.position;
		Gizmo.Enable(this.Rb.transform, null, false, false, false);
	}

	// Token: 0x06001EE2 RID: 7906 RVA: 0x000BE257 File Offset: 0x000BC457
	public void OnDoubleClick()
	{
	}

	// Token: 0x06001EE3 RID: 7907 RVA: 0x000BE25C File Offset: 0x000BC45C
	public void OnDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
		this.firstTouchScreenPos = raycastResult.ScreenPos;
		UICamera.MouseOrTouch mouseOrTouch;
		if (UIGame.ControlScheme == ControlScheme.HANDHELD || Platform.IsMobile)
		{
			mouseOrTouch = UICamera.GetTouch(0, false);
		}
		else
		{
			mouseOrTouch = UICamera.GetTouch(-1, false);
		}
		CastRigidbody.Cast(mouseOrTouch.pos, this.Rb, this.clickOffset);
	}

	// Token: 0x06001EE4 RID: 7908 RVA: 0x000BE2B7 File Offset: 0x000BC4B7
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x000BE2C4 File Offset: 0x000BC4C4
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		if (this == null)
		{
			return;
		}
		if (isPressed)
		{
			if (raycastResult != null)
			{
				this.firstTouchScreenPos = raycastResult.ScreenPos;
				this.clickOffset = raycastResult.Hit.point - base.transform.position;
			}
			if (this.IsDraggable(raycastResult))
			{
				Input.GetKey(KeyCode.LeftControl);
			}
		}
	}

	// Token: 0x06001EE6 RID: 7910 RVA: 0x000BE328 File Offset: 0x000BC528
	public void OnSecondTouchDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
		float num = Vector2.Distance(this.firstTouchScreenPos, this.secondTouchScreenPos);
		float num2 = Vector2.Distance(this.firstTouchScreenPos, raycastResult.ScreenPos);
		float num3 = Vector2.SignedAngle(this.secondTouchScreenPos - this.firstTouchScreenPos, raycastResult.ScreenPos - this.firstTouchScreenPos);
		this.secondTouchScreenPos = raycastResult.ScreenPos;
		float num4 = num2 - num;
		base.transform.localScale *= 1f + num4 * 0.001f;
		base.transform.Rotate(0f, -num3 * 2f, 0f, Space.World);
	}

	// Token: 0x06001EE7 RID: 7911 RVA: 0x000BE3D0 File Offset: 0x000BC5D0
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		this.secondTouchScreenPos = raycastResult.ScreenPos;
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x000BE3DE File Offset: 0x000BC5DE
	private void Start()
	{
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x000BE3E0 File Offset: 0x000BC5E0
	private void Update()
	{
	}

	// Token: 0x0400180D RID: 6157
	public Rigidbody Rb;

	// Token: 0x0400180E RID: 6158
	private Vector2 firstTouchScreenPos;

	// Token: 0x0400180F RID: 6159
	private Vector2 secondTouchScreenPos;

	// Token: 0x04001810 RID: 6160
	private Vector3 clickOffset;
}
