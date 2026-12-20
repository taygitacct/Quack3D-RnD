using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x0200075A RID: 1882
public class UILiveEventGizmo : MonoBehaviour, IClickable, IInteractable, IDraggable
{
	// Token: 0x06003682 RID: 13954 RVA: 0x0017EDCC File Offset: 0x0017CFCC
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x06003683 RID: 13955 RVA: 0x0017EDCF File Offset: 0x0017CFCF
	public bool IsDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return !this.IsSolid && !(base.GetComponent<GizmoWrapper>() != null & Gizmo.isArrowsShowing);
	}

	// Token: 0x06003684 RID: 13956 RVA: 0x0017EDF4 File Offset: 0x0017CFF4
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !raycastResult.IsOccluded && raycastResult.Hit.distance <= 500f;
	}

	// Token: 0x06003685 RID: 13957 RVA: 0x0017EE23 File Offset: 0x0017D023
	public bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06003686 RID: 13958 RVA: 0x0017EE26 File Offset: 0x0017D026
	public void OnClick(Vector3 hitpoint)
	{
		if (!this.IsSolid)
		{
			return;
		}
		this.clickOffset = hitpoint - base.transform.position;
		this.Liquify();
	}

	// Token: 0x06003687 RID: 13959 RVA: 0x0017EE4E File Offset: 0x0017D04E
	public void OnDoubleClick()
	{
	}

	// Token: 0x06003688 RID: 13960 RVA: 0x0017EE50 File Offset: 0x0017D050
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
		this.CastObject(mouseOrTouch.pos);
	}

	// Token: 0x06003689 RID: 13961 RVA: 0x0017EEA0 File Offset: 0x0017D0A0
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x0600368A RID: 13962 RVA: 0x0017EEAD File Offset: 0x0017D0AD
	public void Solidify()
	{
		SelectionManager.Instance.Deselect(base.transform);
		this.IsSolid = true;
	}

	// Token: 0x0600368B RID: 13963 RVA: 0x0017EEC6 File Offset: 0x0017D0C6
	public void Liquify()
	{
		SelectionManager.Instance.Select(base.transform);
		this.IsSolid = false;
	}

	// Token: 0x0600368C RID: 13964 RVA: 0x0017EEE0 File Offset: 0x0017D0E0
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

	// Token: 0x0600368D RID: 13965 RVA: 0x0017EF44 File Offset: 0x0017D144
	public void OnSecondTouchDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
		float num = Vector2.Distance(this.firstTouchScreenPos, this.secondTouchScreenPos);
		float num2 = Vector2.Distance(this.firstTouchScreenPos, raycastResult.ScreenPos);
		float num3 = Vector2.SignedAngle(this.secondTouchScreenPos - this.firstTouchScreenPos, raycastResult.ScreenPos - this.firstTouchScreenPos);
		this.secondTouchScreenPos = raycastResult.ScreenPos;
		float num4 = num2 - num;
		base.transform.localScale *= 1f + num4 * 0.001f;
		base.transform.Rotate(0f, -num3 * 2f, 0f, Space.World);
		Action<Transform> onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate(base.transform);
	}

	// Token: 0x0600368E RID: 13966 RVA: 0x0017F002 File Offset: 0x0017D202
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		this.secondTouchScreenPos = raycastResult.ScreenPos;
	}

	// Token: 0x0600368F RID: 13967 RVA: 0x0017F010 File Offset: 0x0017D210
	public void CastObject(Vector2 screenPoint)
	{
		CastRigidbody.Cast(screenPoint, this.Rb, this.clickOffset);
		Action<Transform> onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate(base.transform);
	}

	// Token: 0x04003476 RID: 13430
	private const int MAX_EDIT_DISTANCE = 500;

	// Token: 0x04003477 RID: 13431
	public Rigidbody Rb;

	// Token: 0x04003478 RID: 13432
	public Action<Transform> OnUpdate;

	// Token: 0x04003479 RID: 13433
	private bool IsSolid = true;

	// Token: 0x0400347A RID: 13434
	private Vector2 firstTouchScreenPos;

	// Token: 0x0400347B RID: 13435
	private Vector2 secondTouchScreenPos;

	// Token: 0x0400347C RID: 13436
	private Vector3 clickOffset;
}
