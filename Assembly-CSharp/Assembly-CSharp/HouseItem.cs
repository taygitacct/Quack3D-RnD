using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x02000379 RID: 889
public class HouseItem : MonoBehaviour, IClickable, IInteractable, IDraggable
{
	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000BADA8 File Offset: 0x000B8FA8
	// (set) Token: 0x06001DFC RID: 7676 RVA: 0x000BADB0 File Offset: 0x000B8FB0
	public bool Locked { get; private set; }

	// Token: 0x06001DFD RID: 7677 RVA: 0x000BADB9 File Offset: 0x000B8FB9
	private float biggestAxis(Vector3 vec)
	{
		return Mathf.Max(vec.x, Mathf.Max(vec.y, vec.z));
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x000BADD8 File Offset: 0x000B8FD8
	private void Update()
	{
		if (!this.initialized)
		{
			return;
		}
		float num = this.biggestAxis(base.transform.localScale) / this.biggestAxis(this.initialAssetScale);
		if (num.ApproximatelyEquals(this.prevAudioScale))
		{
			return;
		}
		EntityCollisionTriggerSFX[] componentsInChildren = base.GetComponentsInChildren<EntityCollisionTriggerSFX>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].ScaleDistance(num);
		}
		this.prevAudioScale = num;
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000BAE41 File Offset: 0x000B9041
	public void CreateRigidbody()
	{
		if (this.Rb == null)
		{
			this.Rb = base.gameObject.AddComponent<Rigidbody>();
			this.Rb.isKinematic = true;
		}
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x000BAE70 File Offset: 0x000B9070
	public void Init(ComHouseItem chItem)
	{
		this.initialAssetScale = base.transform.localScale;
		this.ComSync(chItem);
		this.CreateRigidbody();
		foreach (Collider collider in base.GetComponentsInChildren<Collider>())
		{
			if (!(collider.gameObject == base.gameObject) && (!collider.isTrigger || collider.gameObject.layer != Layers.TRIGGERS))
			{
				ClickForwarder clickForwarder = collider.gameObject.GetComponent<ClickForwarder>();
				if (clickForwarder == null)
				{
					clickForwarder = collider.gameObject.AddComponent<ClickForwarder>();
				}
				clickForwarder.iaParent = this;
			}
		}
		MeshRenderer[] componentsInChildren2 = base.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].receiveShadows = false;
		}
		EntityCollisionTriggerSFX[] componentsInChildren3 = base.GetComponentsInChildren<EntityCollisionTriggerSFX>();
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].gameObject.AddComponent<Rigidbody>().isKinematic = true;
		}
		this.SetCollisionEnabled();
		this.initialized = true;
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000BAF62 File Offset: 0x000B9162
	public void LockUntilServerSync()
	{
		this.Locked = true;
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x000BAF6C File Offset: 0x000B916C
	public void ComSync(ComHouseItem comHouseItem)
	{
		this.Locked = false;
		this.ID = comHouseItem.ID;
		this.ItemID = comHouseItem.ItemID;
		base.transform.position = comHouseItem.Position;
		base.transform.localScale = comHouseItem.Scale;
		base.transform.rotation = Quaternion.Euler(comHouseItem.Rotation);
		this.PlacerID = comHouseItem.PlacerID;
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000BAFEC File Offset: 0x000B91EC
	public void Move(ComHouseItemMove comMove)
	{
		this.Locked = false;
		this.ID = comMove.ID;
		base.transform.position = comMove.Position;
		base.transform.localScale = comMove.Scale;
		base.transform.rotation = Quaternion.Euler(comMove.Rotation);
		this.PlacerID = comMove.PlacerID;
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x000BB060 File Offset: 0x000B9260
	public ComHouseItemMove GenerateMove()
	{
		return new ComHouseItemMove
		{
			ID = this.ID,
			Position = base.transform.position,
			Rotation = base.transform.rotation.eulerAngles,
			Scale = base.transform.localScale,
			PlacerID = this.PlacerID
		};
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x000BB0D4 File Offset: 0x000B92D4
	public ComHouseItem GenerateAdd()
	{
		return new ComHouseItem
		{
			ID = this.ID,
			Position = base.transform.position,
			Rotation = base.transform.rotation.eulerAngles,
			Scale = base.transform.localScale,
			PlacerID = -1,
			ItemID = this.ItemID
		};
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x000BB150 File Offset: 0x000B9350
	private void SetCollisionEnabled()
	{
		Collider[] componentsInChildren = base.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshCollider meshCollider = componentsInChildren[i] as MeshCollider;
			if (meshCollider != null)
			{
				meshCollider.convex = false;
			}
		}
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x000BB18C File Offset: 0x000B938C
	private void SetCollisionDisabled()
	{
		Collider[] componentsInChildren = base.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshCollider meshCollider = componentsInChildren[i] as MeshCollider;
			if (meshCollider != null)
			{
				meshCollider.convex = true;
			}
		}
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x000BB1C7 File Offset: 0x000B93C7
	public void Solidify()
	{
		this.SetCollisionEnabled();
		SelectionManager.Instance.Deselect(base.transform);
		this.IsSolid = true;
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x000BB1E6 File Offset: 0x000B93E6
	public void Liquify()
	{
		this.SetCollisionDisabled();
		SelectionManager.Instance.Select(base.transform);
		this.IsSolid = false;
	}

	// Token: 0x06001E0A RID: 7690 RVA: 0x000BB208 File Offset: 0x000B9408
	public void OnClick(Vector3 hitpoint)
	{
		if (this.Locked)
		{
			Debug.LogWarning("Clicked com locked object");
			return;
		}
		if (!this.IsSolid)
		{
			return;
		}
		this.clickOffset = hitpoint - base.transform.position;
		HousingManager.Instance.houseInstance.OnHouseItemClick(this);
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x000BB258 File Offset: 0x000B9458
	public void OnHover()
	{
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x000BB265 File Offset: 0x000B9465
	public void OnDoubleClick()
	{
	}

	// Token: 0x06001E0D RID: 7693 RVA: 0x000BB268 File Offset: 0x000B9468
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
			if (this.IsDraggable(raycastResult) && Input.GetKey(KeyCode.LeftControl))
			{
				HousingManager.Instance.houseInstance.DuplicateSelected();
			}
		}
	}

	// Token: 0x06001E0E RID: 7694 RVA: 0x000BB2D9 File Offset: 0x000B94D9
	public void CastObject(Vector2 screenPoint)
	{
		CastRigidbody.Cast(screenPoint, this.Rb, this.clickOffset);
	}

	// Token: 0x06001E0F RID: 7695 RVA: 0x000BB2F0 File Offset: 0x000B94F0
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

	// Token: 0x06001E10 RID: 7696 RVA: 0x000BB340 File Offset: 0x000B9540
	public void OnDragStart(Game.InteractableRaycastResult raycastResult)
	{
	}

	// Token: 0x06001E11 RID: 7697 RVA: 0x000BB342 File Offset: 0x000B9542
	public void OnDragEnd()
	{
	}

	// Token: 0x06001E12 RID: 7698 RVA: 0x000BB344 File Offset: 0x000B9544
	public bool IsDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return this.PlacerID == Entities.Instance.me.ID && !this.IsSolid && !(base.GetComponent<GizmoWrapper>() != null & Gizmo.isArrowsShowing);
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x000BB380 File Offset: 0x000B9580
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !raycastResult.IsOccluded && raycastResult.Hit.distance <= 100f && HousingManager.Instance.houseInstance.CanBuild();
	}

	// Token: 0x06001E14 RID: 7700 RVA: 0x000BB3C2 File Offset: 0x000B95C2
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x06001E15 RID: 7701 RVA: 0x000BB3C5 File Offset: 0x000B95C5
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		this.secondTouchScreenPos = raycastResult.ScreenPos;
	}

	// Token: 0x06001E16 RID: 7702 RVA: 0x000BB3D3 File Offset: 0x000B95D3
	public bool IsSecondTouchDraggable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06001E17 RID: 7703 RVA: 0x000BB3D8 File Offset: 0x000B95D8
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

	// Token: 0x04001745 RID: 5957
	public int ID;

	// Token: 0x04001746 RID: 5958
	public int PlacerID;

	// Token: 0x04001747 RID: 5959
	public int ItemID;

	// Token: 0x04001748 RID: 5960
	public Rigidbody Rb;

	// Token: 0x04001749 RID: 5961
	private bool IsSolid = true;

	// Token: 0x0400174B RID: 5963
	private Vector3 initialAssetScale;

	// Token: 0x0400174C RID: 5964
	private float prevAudioScale = -1f;

	// Token: 0x0400174D RID: 5965
	private bool initialized;

	// Token: 0x0400174E RID: 5966
	private Vector2 firstTouchScreenPos;

	// Token: 0x0400174F RID: 5967
	private Vector2 secondTouchScreenPos;

	// Token: 0x04001750 RID: 5968
	private Vector3 clickOffset;

	// Token: 0x04001751 RID: 5969
	private Vector2 firstDragPos;
}
