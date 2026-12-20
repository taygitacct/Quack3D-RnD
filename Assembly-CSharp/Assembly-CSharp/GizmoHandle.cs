using System;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x0200036C RID: 876
public abstract class GizmoHandle : MonoBehaviour, IInteractable
{
	// Token: 0x06001D7C RID: 7548 RVA: 0x000B8F6F File Offset: 0x000B716F
	private void Start()
	{
		this.rend = base.transform.GetChild(0).GetComponent<MeshRenderer>();
		this.color = this.rend.sharedMaterial.GetColor(GizmoHandle.ColorId);
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x000B8FA4 File Offset: 0x000B71A4
	private void Update()
	{
		Color color;
		if ((this.hovered && !GizmoHandle.IsAnyHandleDragging) || this.dragging)
		{
			color = this.color + this.addedColor;
			CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
		}
		else if (GizmoHandle.IsAnyHandleDragging)
		{
			color = this.color - this.subtractedColor;
		}
		else
		{
			color = this.color;
		}
		if (this.rend.isVisible && (!this.hasAppliedColor || color != this.appliedColor))
		{
			RendererPropertyBlock.SetColor(this.rend, 0, GizmoHandle.ColorId, color);
			this.appliedColor = color;
			this.hasAppliedColor = true;
		}
		this.OnUpdate();
		this.hovered = false;
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x000B9059 File Offset: 0x000B7259
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x06001D7F RID: 7551 RVA: 0x000B905B File Offset: 0x000B725B
	public void SetColor(Color color)
	{
		this.color = color;
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x000B9064 File Offset: 0x000B7264
	public void OnHover()
	{
		this.hovered = true;
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x000B906D File Offset: 0x000B726D
	public virtual void OnDragStart(Game.InteractableRaycastResult raycastResult)
	{
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x000B906F File Offset: 0x000B726F
	public virtual void OnDragEnd()
	{
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x000B9074 File Offset: 0x000B7274
	public virtual void OnPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
		if (isPressed)
		{
			this.dragging = true;
			GizmoHandle.IsAnyHandleDragging = true;
			this.ClickOffset = raycastResult.Hit.point - base.transform.position;
			Action action = this.onDragStart;
			if (action == null)
			{
				return;
			}
			action();
			return;
		}
		else
		{
			this.dragging = false;
			GizmoHandle.IsAnyHandleDragging = false;
			Action action2 = this.onDragEnd;
			if (action2 == null)
			{
				return;
			}
			action2();
			return;
		}
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x000B90E4 File Offset: 0x000B72E4
	public virtual bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return raycastResult.Hit.distance <= 100f;
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x000B9109 File Offset: 0x000B7309
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.Gizmo;
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x000B910C File Offset: 0x000B730C
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x040016E1 RID: 5857
	protected static bool IsAnyHandleDragging = false;

	// Token: 0x040016E2 RID: 5858
	protected bool hovered;

	// Token: 0x040016E3 RID: 5859
	protected bool dragging;

	// Token: 0x040016E4 RID: 5860
	protected Color color;

	// Token: 0x040016E5 RID: 5861
	protected Vector3 ClickOffset;

	// Token: 0x040016E6 RID: 5862
	private Color addedColor = new Color(0.7f, 0.7f, 0.7f, 0.3f);

	// Token: 0x040016E7 RID: 5863
	private Color subtractedColor = new Color(0.1f, 0.1f, 0.1f, 0.5f);

	// Token: 0x040016E8 RID: 5864
	public Action onDragStart;

	// Token: 0x040016E9 RID: 5865
	public Action onDragEnd;

	// Token: 0x040016EA RID: 5866
	public int Priority = 1;

	// Token: 0x040016EB RID: 5867
	private static readonly int ColorId = Shader.PropertyToID("_Color");

	// Token: 0x040016EC RID: 5868
	private MeshRenderer rend;

	// Token: 0x040016ED RID: 5869
	private Color appliedColor;

	// Token: 0x040016EE RID: 5870
	private bool hasAppliedColor;
}
