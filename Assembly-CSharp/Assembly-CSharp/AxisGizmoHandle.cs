using System;
using UnityEngine;

// Token: 0x0200036A RID: 874
public class AxisGizmoHandle : GizmoHandle, IDraggable, IInteractable, IClickable
{
	// Token: 0x06001D50 RID: 7504 RVA: 0x000B77A5 File Offset: 0x000B59A5
	public override void OnPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		if (isPressed)
		{
			this.startPosition = base.transform.position;
		}
		base.OnPress(raycastResult, isPressed);
	}

	// Token: 0x06001D51 RID: 7505 RVA: 0x000B77C4 File Offset: 0x000B59C4
	protected override void OnUpdate()
	{
		if (this.dragging)
		{
			Vector3 vector = base.transform.position + this.ClickOffset;
			Vector3 a = Vector3.Project(Game.Instance.cam.transform.position - vector, base.transform.forward);
			Vector3 inNormal = Game.Instance.cam.transform.position - (a + vector);
			Plane plane = new Plane(inNormal, vector);
			Ray ray = Game.Instance.cam.ScreenPointToRay(UICamera.lastEventPosition);
			float distance;
			if (plane.Raycast(ray, out distance))
			{
				Vector3 vector2 = Vector3.Project(ray.GetPoint(distance) - vector, base.transform.forward);
				if ((base.transform.position + vector2 - this.startPosition).magnitude > 100f)
				{
					return;
				}
				this.onUpdate(this, vector2);
			}
		}
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x000B78CD File Offset: 0x000B5ACD
	public void OnDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
	}

	// Token: 0x06001D53 RID: 7507 RVA: 0x000B78CF File Offset: 0x000B5ACF
	public void OnClick(Vector3 hitpoint)
	{
	}

	// Token: 0x06001D54 RID: 7508 RVA: 0x000B78D1 File Offset: 0x000B5AD1
	public void OnDoubleClick()
	{
	}

	// Token: 0x06001D55 RID: 7509 RVA: 0x000B78D3 File Offset: 0x000B5AD3
	public bool IsDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x000B78D6 File Offset: 0x000B5AD6
	public bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return false;
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x000B78D9 File Offset: 0x000B5AD9
	public void OnSecondTouchDrag(Game.InteractableRaycastResult raycastResult, Game.InteractableRaycastResult prevRaycastResult)
	{
	}

	// Token: 0x040016C3 RID: 5827
	public Action<AxisGizmoHandle, Vector3> onUpdate;

	// Token: 0x040016C4 RID: 5828
	private Vector3 startPosition;
}
