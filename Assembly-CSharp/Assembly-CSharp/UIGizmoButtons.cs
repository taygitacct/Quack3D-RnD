using System;
using UnityEngine;

// Token: 0x0200074E RID: 1870
public class UIGizmoButtons : UIWindow
{
	// Token: 0x060035EA RID: 13802 RVA: 0x0017A468 File Offset: 0x00178668
	public void Show(Gizmo gizmo)
	{
		this.Clear();
		this.gizmo = gizmo;
	}

	// Token: 0x060035EB RID: 13803 RVA: 0x0017A477 File Offset: 0x00178677
	private void Clear()
	{
		if (this.gizmo != null)
		{
			UnityEngine.Object.Destroy(this.gizmo.gameObject);
			this.gizmo = null;
		}
	}

	// Token: 0x060035EC RID: 13804 RVA: 0x0017A49E File Offset: 0x0017869E
	private void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x060035ED RID: 13805 RVA: 0x0017A4A6 File Offset: 0x001786A6
	private void Start()
	{
		this.UpdatePosition();
		this.posRotScale.Init((int)Gizmo.currentType);
		this.localGlobal.Init((int)Gizmo.currentMode);
		this.updateButtonState();
	}

	// Token: 0x060035EE RID: 13806 RVA: 0x0017A4D4 File Offset: 0x001786D4
	private void OnEnable()
	{
		UIMultiButton uimultiButton = this.posRotScale;
		uimultiButton.onClick = (Action)Delegate.Combine(uimultiButton.onClick, new Action(this.OnPosRotScaleClick));
		UIMultiButton uimultiButton2 = this.localGlobal;
		uimultiButton2.onClick = (Action)Delegate.Combine(uimultiButton2.onClick, new Action(this.OnLocalGlobalClick));
		UIEventListener uieventListener = UIEventListener.Get(this.btnSettings.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSettingsClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnRemove.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnRemoveClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnReset.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnResetClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnDuplicate.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnDuplicateClicked));
	}

	// Token: 0x060035EF RID: 13807 RVA: 0x0017A5F4 File Offset: 0x001787F4
	private void OnDisable()
	{
		UIMultiButton uimultiButton = this.posRotScale;
		uimultiButton.onClick = (Action)Delegate.Remove(uimultiButton.onClick, new Action(this.OnPosRotScaleClick));
		UIMultiButton uimultiButton2 = this.localGlobal;
		uimultiButton2.onClick = (Action)Delegate.Remove(uimultiButton2.onClick, new Action(this.OnLocalGlobalClick));
		UIEventListener uieventListener = UIEventListener.Get(this.btnSettings.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSettingsClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnRemove.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnRemoveClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnReset.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnResetClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnDuplicate.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnDuplicateClicked));
	}

	// Token: 0x060035F0 RID: 13808 RVA: 0x0017A714 File Offset: 0x00178914
	private void updateButtonState()
	{
		this.posRotScale.gameObject.SetActive(Gizmo.isArrowsShowing);
		this.localGlobal.gameObject.SetActive(Gizmo.isArrowsShowing);
		this.btnRemove.gameObject.SetActive(!Gizmo.isArrowsShowing);
		this.btnReset.gameObject.SetActive(!Gizmo.isArrowsShowing);
		this.btnDuplicate.gameObject.SetActive(!Gizmo.isArrowsShowing);
		this.grid.Reposition();
	}

	// Token: 0x060035F1 RID: 13809 RVA: 0x0017A79E File Offset: 0x0017899E
	private void OnSettingsClicked(GameObject go)
	{
		this.gizmo.ShowArrows(true);
		this.updateButtonState();
	}

	// Token: 0x060035F2 RID: 13810 RVA: 0x0017A7B2 File Offset: 0x001789B2
	private void OnRemoveClicked(GameObject go)
	{
		HousingManager.Instance.houseInstance.DeleteSelectedItem();
	}

	// Token: 0x060035F3 RID: 13811 RVA: 0x0017A7C3 File Offset: 0x001789C3
	private void OnDuplicateClicked(GameObject go)
	{
		HousingManager.Instance.houseInstance.DuplicateSelected();
	}

	// Token: 0x060035F4 RID: 13812 RVA: 0x0017A7D4 File Offset: 0x001789D4
	private void OnResetClicked(GameObject go)
	{
		this.gizmo.Revert();
	}

	// Token: 0x060035F5 RID: 13813 RVA: 0x0017A7E1 File Offset: 0x001789E1
	private void OnPosRotScaleClick()
	{
		this.gizmo.SetGizmoType((Gizmo.GizmoType)this.posRotScale.CurrrentOption);
	}

	// Token: 0x060035F6 RID: 13814 RVA: 0x0017A7F9 File Offset: 0x001789F9
	private void OnLocalGlobalClick()
	{
		this.gizmo.SetGizmoMode((Gizmo.GizmoMode)this.localGlobal.CurrrentOption);
	}

	// Token: 0x060035F7 RID: 13815 RVA: 0x0017A814 File Offset: 0x00178A14
	private void UpdatePosition()
	{
		Camera cam = Game.Instance.cam;
		Camera uiCamera = Game.Instance.uiCamera;
		Vector2 vector = cam.WorldToScreenPoint(this.gizmo.center);
		Vector2 b = new Vector2((float)(uiCamera.pixelWidth / 12), (float)(uiCamera.pixelHeight / 7));
		vector += b;
		base.transform.position = uiCamera.ScreenToWorldPoint(vector);
		Vector3[] worldCorners = uiCamera.GetWorldCorners();
		if (this.Bounds.worldCorners[1].y > worldCorners[1].y)
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + (worldCorners[1].y - this.Bounds.worldCorners[1].y), base.transform.position.z);
		}
	}

	// Token: 0x060035F8 RID: 13816 RVA: 0x0017A914 File Offset: 0x00178B14
	private void Update()
	{
		this.UpdatePosition();
	}

	// Token: 0x040033C7 RID: 13255
	public UIWidget Bounds;

	// Token: 0x040033C8 RID: 13256
	public UIMultiButton posRotScale;

	// Token: 0x040033C9 RID: 13257
	public UIMultiButton localGlobal;

	// Token: 0x040033CA RID: 13258
	public UIButton btnSettings;

	// Token: 0x040033CB RID: 13259
	public UIButton btnRemove;

	// Token: 0x040033CC RID: 13260
	public UIButton btnReset;

	// Token: 0x040033CD RID: 13261
	public UIButton btnDuplicate;

	// Token: 0x040033CE RID: 13262
	public UIGrid grid;

	// Token: 0x040033CF RID: 13263
	private Gizmo gizmo;
}
