using System;
using UnityEngine;

// Token: 0x0200036B RID: 875
public class Gizmo : MonoBehaviour
{
	// Token: 0x06001D59 RID: 7513 RVA: 0x000B78E4 File Offset: 0x000B5AE4
	private void OnDestroy()
	{
		UnityEngine.Object.Destroy(this.controls.gameObject);
		PositionGizmoHandle positionGizmoHandle = this.xPos;
		positionGizmoHandle.onUpdate = (Action<AxisGizmoHandle, Vector3>)Delegate.Remove(positionGizmoHandle.onUpdate, new Action<AxisGizmoHandle, Vector3>(this.OnPositionHandleUpdate));
		PositionGizmoHandle positionGizmoHandle2 = this.yPos;
		positionGizmoHandle2.onUpdate = (Action<AxisGizmoHandle, Vector3>)Delegate.Remove(positionGizmoHandle2.onUpdate, new Action<AxisGizmoHandle, Vector3>(this.OnPositionHandleUpdate));
		PositionGizmoHandle positionGizmoHandle3 = this.zPos;
		positionGizmoHandle3.onUpdate = (Action<AxisGizmoHandle, Vector3>)Delegate.Remove(positionGizmoHandle3.onUpdate, new Action<AxisGizmoHandle, Vector3>(this.OnPositionHandleUpdate));
		PositionGizmoHandle positionGizmoHandle4 = this.xPos;
		positionGizmoHandle4.onDragStart = (Action)Delegate.Remove(positionGizmoHandle4.onDragStart, new Action(this.OnDragStart));
		PositionGizmoHandle positionGizmoHandle5 = this.yPos;
		positionGizmoHandle5.onDragStart = (Action)Delegate.Remove(positionGizmoHandle5.onDragStart, new Action(this.OnDragStart));
		PositionGizmoHandle positionGizmoHandle6 = this.zPos;
		positionGizmoHandle6.onDragStart = (Action)Delegate.Remove(positionGizmoHandle6.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle = this.xScale;
		scaleGizmoHandle.onUpdate = (Action<ScaleGizmoHandle>)Delegate.Remove(scaleGizmoHandle.onUpdate, new Action<ScaleGizmoHandle>(this.OnScaleHandleUpdate));
		ScaleGizmoHandle scaleGizmoHandle2 = this.yScale;
		scaleGizmoHandle2.onUpdate = (Action<ScaleGizmoHandle>)Delegate.Remove(scaleGizmoHandle2.onUpdate, new Action<ScaleGizmoHandle>(this.OnScaleHandleUpdate));
		ScaleGizmoHandle scaleGizmoHandle3 = this.zScale;
		scaleGizmoHandle3.onUpdate = (Action<ScaleGizmoHandle>)Delegate.Remove(scaleGizmoHandle3.onUpdate, new Action<ScaleGizmoHandle>(this.OnScaleHandleUpdate));
		ScaleGizmoHandle scaleGizmoHandle4 = this.xScale;
		scaleGizmoHandle4.onDragStart = (Action)Delegate.Remove(scaleGizmoHandle4.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle5 = this.yScale;
		scaleGizmoHandle5.onDragStart = (Action)Delegate.Remove(scaleGizmoHandle5.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle6 = this.zScale;
		scaleGizmoHandle6.onDragStart = (Action)Delegate.Remove(scaleGizmoHandle6.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle7 = this.xScale;
		scaleGizmoHandle7.onDragEnd = (Action)Delegate.Remove(scaleGizmoHandle7.onDragEnd, new Action(this.OnScalerDragEnd));
		ScaleGizmoHandle scaleGizmoHandle8 = this.yScale;
		scaleGizmoHandle8.onDragEnd = (Action)Delegate.Remove(scaleGizmoHandle8.onDragEnd, new Action(this.OnScalerDragEnd));
		ScaleGizmoHandle scaleGizmoHandle9 = this.zScale;
		scaleGizmoHandle9.onDragEnd = (Action)Delegate.Remove(scaleGizmoHandle9.onDragEnd, new Action(this.OnScalerDragEnd));
		RotationGizmoHandle rotationGizmoHandle = this.xRot;
		rotationGizmoHandle.onUpdate = (Action<float>)Delegate.Remove(rotationGizmoHandle.onUpdate, new Action<float>(this.OnXRotationUpdate));
		RotationGizmoHandle rotationGizmoHandle2 = this.yRot;
		rotationGizmoHandle2.onUpdate = (Action<float>)Delegate.Remove(rotationGizmoHandle2.onUpdate, new Action<float>(this.OnYRotationUpdate));
		RotationGizmoHandle rotationGizmoHandle3 = this.zRot;
		rotationGizmoHandle3.onUpdate = (Action<float>)Delegate.Remove(rotationGizmoHandle3.onUpdate, new Action<float>(this.OnZRotationUpdate));
		RotationGizmoHandle rotationGizmoHandle4 = this.xRot;
		rotationGizmoHandle4.onDragStart = (Action)Delegate.Remove(rotationGizmoHandle4.onDragStart, new Action(this.OnDragStart));
		RotationGizmoHandle rotationGizmoHandle5 = this.yRot;
		rotationGizmoHandle5.onDragStart = (Action)Delegate.Remove(rotationGizmoHandle5.onDragStart, new Action(this.OnDragStart));
		RotationGizmoHandle rotationGizmoHandle6 = this.zRot;
		rotationGizmoHandle6.onDragStart = (Action)Delegate.Remove(rotationGizmoHandle6.onDragStart, new Action(this.OnDragStart));
		RotationGizmoHandle rotationGizmoHandle7 = this.xRot;
		rotationGizmoHandle7.onDragEnd = (Action)Delegate.Remove(rotationGizmoHandle7.onDragEnd, new Action(this.OnRotatorDragEnd));
		RotationGizmoHandle rotationGizmoHandle8 = this.yRot;
		rotationGizmoHandle8.onDragEnd = (Action)Delegate.Remove(rotationGizmoHandle8.onDragEnd, new Action(this.OnRotatorDragEnd));
		RotationGizmoHandle rotationGizmoHandle9 = this.zRot;
		rotationGizmoHandle9.onDragEnd = (Action)Delegate.Remove(rotationGizmoHandle9.onDragEnd, new Action(this.OnRotatorDragEnd));
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x06001D5A RID: 7514 RVA: 0x000B7CA9 File Offset: 0x000B5EA9
	// (set) Token: 0x06001D5B RID: 7515 RVA: 0x000B7CB1 File Offset: 0x000B5EB1
	public Vector3 center { get; private set; }

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000B7CBA File Offset: 0x000B5EBA
	// (set) Token: 0x06001D5D RID: 7517 RVA: 0x000B7CC1 File Offset: 0x000B5EC1
	public static Gizmo.GizmoType currentType { get; private set; }

	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000B7CC9 File Offset: 0x000B5EC9
	// (set) Token: 0x06001D5F RID: 7519 RVA: 0x000B7CD0 File Offset: 0x000B5ED0
	public static Gizmo.GizmoMode currentMode { get; private set; }

	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000B7CD8 File Offset: 0x000B5ED8
	// (set) Token: 0x06001D61 RID: 7521 RVA: 0x000B7CDF File Offset: 0x000B5EDF
	public static bool isGlobal { get; private set; }

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x06001D62 RID: 7522 RVA: 0x000B7CE7 File Offset: 0x000B5EE7
	// (set) Token: 0x06001D63 RID: 7523 RVA: 0x000B7CEE File Offset: 0x000B5EEE
	public static bool isArrowsShowing { get; private set; }

	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x06001D64 RID: 7524 RVA: 0x000B7CF8 File Offset: 0x000B5EF8
	private float scale
	{
		get
		{
			return (Game.Instance.cam.transform.position - this.center).magnitude / 10f;
		}
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x000B7D34 File Offset: 0x000B5F34
	public static void Enable(Transform target, Action<Transform> onUpdate = null, bool showControls = false, bool mapEditorMode = false, bool allowFullRotation = false)
	{
		if (target.gameObject.GetComponent<GizmoWrapper>())
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Housing/Gizmo/Gizmo"));
		Gizmo component = gameObject.GetComponent<Gizmo>();
		component.controls = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Housing/Gizmo/GizmoButtons"), UIManager.Instance.transform).GetComponent<UIGizmoButtons>();
		component.Init(gameObject, target, onUpdate, showControls, mapEditorMode, allowFullRotation);
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x000B7D9A File Offset: 0x000B5F9A
	public static void Disable(Transform target)
	{
		if (target == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(target.GetComponentInChildren<GizmoWrapper>());
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x000B7DB4 File Offset: 0x000B5FB4
	public void Revert()
	{
		this.target.transform.position = this.initialPosition;
		this.target.transform.rotation = this.initialRotation;
		this.target.transform.localScale = this.initialScale;
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x000B7E03 File Offset: 0x000B6003
	public void ShowArrows(bool isArrowsShowing)
	{
		Gizmo.isArrowsShowing = !Gizmo.isArrowsShowing;
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x000B7E14 File Offset: 0x000B6014
	private void Init(GameObject gizmoGO, Transform target, Action<Transform> onUpdate, bool showControls = false, bool mapEditorMode = false, bool allowFullRotation = false)
	{
		this.target = target;
		this.initialPosition = target.transform.position;
		this.initialRotation = target.transform.rotation;
		this.initialScale = target.transform.localScale;
		this.gizmoGO = gizmoGO;
		this.OnUpdate = onUpdate;
		this.mapEditorMode = mapEditorMode;
		this.allowFullRotation = allowFullRotation;
		Gizmo.isArrowsShowing = !showControls;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.xPos.gameObject);
		UnityEngine.Object.Destroy(gameObject.GetComponent<PositionGizmoHandle>());
		ScaleGizmoHandle scaleGizmoHandle = gameObject.AddComponent<ScaleGizmoHandle>();
		this.xScale = UnityEngine.Object.Instantiate<ScaleGizmoHandle>(scaleGizmoHandle, base.transform);
		foreach (ClickForwarder clickForwarder in this.xScale.GetComponentsInChildren<ClickForwarder>())
		{
			clickForwarder.clickParentGO = null;
			clickForwarder.iaParent = this.xScale;
		}
		this.yScale = UnityEngine.Object.Instantiate<ScaleGizmoHandle>(scaleGizmoHandle, base.transform);
		foreach (ClickForwarder clickForwarder2 in this.yScale.GetComponentsInChildren<ClickForwarder>())
		{
			clickForwarder2.clickParentGO = null;
			clickForwarder2.iaParent = this.yScale;
		}
		this.zScale = UnityEngine.Object.Instantiate<ScaleGizmoHandle>(scaleGizmoHandle, base.transform);
		foreach (ClickForwarder clickForwarder3 in this.zScale.GetComponentsInChildren<ClickForwarder>())
		{
			clickForwarder3.clickParentGO = null;
			clickForwarder3.iaParent = this.zScale;
		}
		UnityEngine.Object.Destroy(scaleGizmoHandle.gameObject);
		this.controls.Show(this);
		this.target.gameObject.AddComponent<GizmoWrapper>().Init(gizmoGO, this);
		this.refresh();
		PositionGizmoHandle positionGizmoHandle = this.xPos;
		positionGizmoHandle.onUpdate = (Action<AxisGizmoHandle, Vector3>)Delegate.Combine(positionGizmoHandle.onUpdate, new Action<AxisGizmoHandle, Vector3>(this.OnPositionHandleUpdate));
		PositionGizmoHandle positionGizmoHandle2 = this.yPos;
		positionGizmoHandle2.onUpdate = (Action<AxisGizmoHandle, Vector3>)Delegate.Combine(positionGizmoHandle2.onUpdate, new Action<AxisGizmoHandle, Vector3>(this.OnPositionHandleUpdate));
		PositionGizmoHandle positionGizmoHandle3 = this.zPos;
		positionGizmoHandle3.onUpdate = (Action<AxisGizmoHandle, Vector3>)Delegate.Combine(positionGizmoHandle3.onUpdate, new Action<AxisGizmoHandle, Vector3>(this.OnPositionHandleUpdate));
		PositionGizmoHandle positionGizmoHandle4 = this.xPos;
		positionGizmoHandle4.onDragStart = (Action)Delegate.Combine(positionGizmoHandle4.onDragStart, new Action(this.OnDragStart));
		PositionGizmoHandle positionGizmoHandle5 = this.yPos;
		positionGizmoHandle5.onDragStart = (Action)Delegate.Combine(positionGizmoHandle5.onDragStart, new Action(this.OnDragStart));
		PositionGizmoHandle positionGizmoHandle6 = this.zPos;
		positionGizmoHandle6.onDragStart = (Action)Delegate.Combine(positionGizmoHandle6.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle2 = this.xScale;
		scaleGizmoHandle2.onUpdate = (Action<ScaleGizmoHandle>)Delegate.Combine(scaleGizmoHandle2.onUpdate, new Action<ScaleGizmoHandle>(this.OnScaleHandleUpdate));
		ScaleGizmoHandle scaleGizmoHandle3 = this.yScale;
		scaleGizmoHandle3.onUpdate = (Action<ScaleGizmoHandle>)Delegate.Combine(scaleGizmoHandle3.onUpdate, new Action<ScaleGizmoHandle>(this.OnScaleHandleUpdate));
		ScaleGizmoHandle scaleGizmoHandle4 = this.zScale;
		scaleGizmoHandle4.onUpdate = (Action<ScaleGizmoHandle>)Delegate.Combine(scaleGizmoHandle4.onUpdate, new Action<ScaleGizmoHandle>(this.OnScaleHandleUpdate));
		ScaleGizmoHandle scaleGizmoHandle5 = this.xScale;
		scaleGizmoHandle5.onDragStart = (Action)Delegate.Combine(scaleGizmoHandle5.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle6 = this.yScale;
		scaleGizmoHandle6.onDragStart = (Action)Delegate.Combine(scaleGizmoHandle6.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle7 = this.zScale;
		scaleGizmoHandle7.onDragStart = (Action)Delegate.Combine(scaleGizmoHandle7.onDragStart, new Action(this.OnDragStart));
		ScaleGizmoHandle scaleGizmoHandle8 = this.xScale;
		scaleGizmoHandle8.onDragEnd = (Action)Delegate.Combine(scaleGizmoHandle8.onDragEnd, new Action(this.OnScalerDragEnd));
		ScaleGizmoHandle scaleGizmoHandle9 = this.yScale;
		scaleGizmoHandle9.onDragEnd = (Action)Delegate.Combine(scaleGizmoHandle9.onDragEnd, new Action(this.OnScalerDragEnd));
		ScaleGizmoHandle scaleGizmoHandle10 = this.zScale;
		scaleGizmoHandle10.onDragEnd = (Action)Delegate.Combine(scaleGizmoHandle10.onDragEnd, new Action(this.OnScalerDragEnd));
		RotationGizmoHandle rotationGizmoHandle = this.xRot;
		rotationGizmoHandle.onUpdate = (Action<float>)Delegate.Combine(rotationGizmoHandle.onUpdate, new Action<float>(this.OnXRotationUpdate));
		RotationGizmoHandle rotationGizmoHandle2 = this.yRot;
		rotationGizmoHandle2.onUpdate = (Action<float>)Delegate.Combine(rotationGizmoHandle2.onUpdate, new Action<float>(this.OnYRotationUpdate));
		RotationGizmoHandle rotationGizmoHandle3 = this.zRot;
		rotationGizmoHandle3.onUpdate = (Action<float>)Delegate.Combine(rotationGizmoHandle3.onUpdate, new Action<float>(this.OnZRotationUpdate));
		RotationGizmoHandle rotationGizmoHandle4 = this.xRot;
		rotationGizmoHandle4.onDragStart = (Action)Delegate.Combine(rotationGizmoHandle4.onDragStart, new Action(this.OnDragStart));
		RotationGizmoHandle rotationGizmoHandle5 = this.yRot;
		rotationGizmoHandle5.onDragStart = (Action)Delegate.Combine(rotationGizmoHandle5.onDragStart, new Action(this.OnDragStart));
		RotationGizmoHandle rotationGizmoHandle6 = this.zRot;
		rotationGizmoHandle6.onDragStart = (Action)Delegate.Combine(rotationGizmoHandle6.onDragStart, new Action(this.OnDragStart));
		RotationGizmoHandle rotationGizmoHandle7 = this.xRot;
		rotationGizmoHandle7.onDragEnd = (Action)Delegate.Combine(rotationGizmoHandle7.onDragEnd, new Action(this.OnRotatorDragEnd));
		RotationGizmoHandle rotationGizmoHandle8 = this.yRot;
		rotationGizmoHandle8.onDragEnd = (Action)Delegate.Combine(rotationGizmoHandle8.onDragEnd, new Action(this.OnRotatorDragEnd));
		RotationGizmoHandle rotationGizmoHandle9 = this.zRot;
		rotationGizmoHandle9.onDragEnd = (Action)Delegate.Combine(rotationGizmoHandle9.onDragEnd, new Action(this.OnRotatorDragEnd));
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x000B8343 File Offset: 0x000B6543
	private void OnRotatorDragEnd()
	{
		this.globalRotation = Quaternion.identity;
	}

	// Token: 0x1400008E RID: 142
	// (add) Token: 0x06001D6B RID: 7531 RVA: 0x000B8350 File Offset: 0x000B6550
	// (remove) Token: 0x06001D6C RID: 7532 RVA: 0x000B8384 File Offset: 0x000B6584
	public static event Action<Transform> OnCtrlDragDuplicate;

	// Token: 0x06001D6D RID: 7533 RVA: 0x000B83B8 File Offset: 0x000B65B8
	private void OnDragStart()
	{
		if (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
		{
			this.pendingCtrlDupe = false;
			return;
		}
		if (this.mapEditorMode)
		{
			this.pendingCtrlDupe = true;
			return;
		}
		if (Input.GetKey(KeyCode.LeftControl) && HousingManager.Instance != null && HousingManager.Instance.houseInstance != null)
		{
			HousingManager.Instance.houseInstance.DuplicateSelected();
		}
	}

	// Token: 0x06001D6E RID: 7534 RVA: 0x000B842C File Offset: 0x000B662C
	private void FireCtrlDupeOnFirstMove()
	{
		if (!this.pendingCtrlDupe)
		{
			return;
		}
		this.pendingCtrlDupe = false;
		Action<Transform> onCtrlDragDuplicate = Gizmo.OnCtrlDragDuplicate;
		if (onCtrlDragDuplicate == null)
		{
			return;
		}
		onCtrlDragDuplicate(this.target);
	}

	// Token: 0x06001D6F RID: 7535 RVA: 0x000B8453 File Offset: 0x000B6653
	private void OnScalerDragEnd()
	{
	}

	// Token: 0x06001D70 RID: 7536 RVA: 0x000B8458 File Offset: 0x000B6658
	private void OnXRotationUpdate(float delta)
	{
		if (delta != 0f)
		{
			this.FireCtrlDupeOnFirstMove();
		}
		this.target.RotateAround(this.center, this.xRot.transform.forward, delta);
		this.globalRotation *= Quaternion.Euler(base.transform.right * delta);
		Action<Transform> onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate(this.target);
	}

	// Token: 0x06001D71 RID: 7537 RVA: 0x000B84D4 File Offset: 0x000B66D4
	private void OnYRotationUpdate(float delta)
	{
		if (delta != 0f)
		{
			this.FireCtrlDupeOnFirstMove();
		}
		this.target.RotateAround(this.center, this.yRot.transform.forward, delta);
		this.globalRotation *= Quaternion.Euler(base.transform.up * delta);
		Action<Transform> onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate(this.target);
	}

	// Token: 0x06001D72 RID: 7538 RVA: 0x000B8550 File Offset: 0x000B6750
	private void OnZRotationUpdate(float delta)
	{
		if (delta != 0f)
		{
			this.FireCtrlDupeOnFirstMove();
		}
		this.target.RotateAround(this.center, this.zRot.transform.forward, delta);
		this.globalRotation *= Quaternion.Euler(base.transform.forward * delta);
		Action<Transform> onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate(this.target);
	}

	// Token: 0x06001D73 RID: 7539 RVA: 0x000B85CC File Offset: 0x000B67CC
	private void OnPositionHandleUpdate(AxisGizmoHandle axisHandle, Vector3 delta)
	{
		if (Gizmo.currentType != Gizmo.GizmoType.Position)
		{
			return;
		}
		PositionGizmoHandle positionGizmoHandle = axisHandle as PositionGizmoHandle;
		if (positionGizmoHandle != null)
		{
			if (delta.sqrMagnitude > 0f)
			{
				this.FireCtrlDupeOnFirstMove();
			}
			this.target.position = positionGizmoHandle.GetNewTargetPosition(this.target, delta);
			base.transform.position = this.target.position;
		}
		Action<Transform> onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate(this.target);
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x000B864C File Offset: 0x000B684C
	private void OnScaleHandleUpdate(ScaleGizmoHandle scaleHandle)
	{
		if (Gizmo.currentType != Gizmo.GizmoType.Scale)
		{
			return;
		}
		if (Gizmo.currentMode == Gizmo.GizmoMode.Global)
		{
			this.target.localScale = scaleHandle.GetNewTargetGlobalScale(this.target);
		}
		else if (Gizmo.currentMode == Gizmo.GizmoMode.Local)
		{
			this.target.localScale = scaleHandle.GetNewTargetLocalScale(this.target);
		}
		Action<Transform> onUpdate = this.OnUpdate;
		if (onUpdate == null)
		{
			return;
		}
		onUpdate(this.target);
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x000B86B7 File Offset: 0x000B68B7
	private void Update()
	{
		this.refresh();
	}

	// Token: 0x06001D76 RID: 7542 RVA: 0x000B86BF File Offset: 0x000B68BF
	public void SetGizmoType(Gizmo.GizmoType type)
	{
		Gizmo.currentType = type;
	}

	// Token: 0x06001D77 RID: 7543 RVA: 0x000B86C7 File Offset: 0x000B68C7
	public void SetGizmoMode(Gizmo.GizmoMode mode)
	{
		Gizmo.currentMode = mode;
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x000B86D0 File Offset: 0x000B68D0
	private void refresh()
	{
		base.transform.position = this.target.transform.position;
		Bounds meshBounds = Util.GetMeshBounds(this.target.gameObject);
		this.bounds = meshBounds;
		Transform[] componentsInChildren = this.target.transform.GetComponentsInChildren<Transform>();
		this.center = Vector3.zero;
		int num = 0;
		Transform[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			MeshRenderer component = array[i].GetComponent<MeshRenderer>();
			if (component != null)
			{
				num++;
				this.center += component.bounds.center;
			}
		}
		if (num == 0)
		{
			this.center = this.target.transform.position;
		}
		else
		{
			this.center /= (float)num;
		}
		if (Gizmo.currentType == Gizmo.GizmoType.Position && Gizmo.isArrowsShowing)
		{
			if (Gizmo.currentMode == Gizmo.GizmoMode.Global)
			{
				this.xPos.transform.position = this.center + new Vector3(this.scale, 0f, 0f);
				this.xPos.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
				this.yPos.transform.position = this.center + new Vector3(0f, this.scale, 0f);
				this.yPos.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
				this.zPos.transform.position = this.center + new Vector3(0f, 0f, this.scale);
				this.zPos.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
			}
			else
			{
				this.xPos.transform.position = this.center + this.target.right * this.scale;
				this.xPos.transform.rotation = this.target.rotation * Quaternion.Euler(0f, 90f, 0f);
				this.yPos.transform.position = this.center + this.target.up * this.scale;
				this.yPos.transform.rotation = this.target.rotation * Quaternion.Euler(-90f, 0f, 0f);
				this.zPos.transform.position = this.center + this.target.forward * this.scale;
				this.zPos.transform.rotation = this.target.rotation;
			}
			this.xPos.transform.localScale = Vector3.one * this.scale;
			this.yPos.transform.localScale = Vector3.one * this.scale;
			this.zPos.transform.localScale = Vector3.one * this.scale;
			this.xPos.SetColor(Color.red * 0.8f);
			this.yPos.SetColor(Color.green * 0.8f);
			this.zPos.SetColor(Color.blue * 0.8f);
			this.SetPositionerActive(true);
		}
		else
		{
			this.SetPositionerActive(false);
		}
		if (Gizmo.currentType == Gizmo.GizmoType.Scale && Gizmo.isArrowsShowing)
		{
			this.xScale.transform.position = this.center + this.target.right * this.scale;
			this.xScale.transform.rotation = this.target.rotation * Quaternion.Euler(0f, 90f, 0f);
			this.yScale.transform.position = this.center + this.target.up * this.scale;
			this.yScale.transform.rotation = this.target.rotation * Quaternion.Euler(-90f, 90f, 0f);
			this.zScale.transform.position = this.center + this.target.forward * this.scale;
			this.zScale.transform.rotation = this.target.rotation;
			this.xScale.SetColor(Color.cyan * 0.8f);
			this.yScale.SetColor(Color.cyan * 0.8f);
			this.zScale.SetColor(Color.cyan * 0.8f);
			if (Gizmo.currentMode == Gizmo.GizmoMode.Global)
			{
				this.xScale.gameObject.SetActive(false);
				this.yScale.gameObject.SetActive(false);
				this.zScale.gameObject.SetActive(true);
			}
			else
			{
				this.xScale.gameObject.SetActive(true);
				this.yScale.gameObject.SetActive(true);
				this.zScale.gameObject.SetActive(true);
			}
			this.xScale.transform.localScale = Vector3.one * this.scale;
			this.yScale.transform.localScale = Vector3.one * this.scale;
			this.zScale.transform.localScale = Vector3.one * this.scale;
		}
		else
		{
			this.xScale.gameObject.SetActive(false);
			this.yScale.gameObject.SetActive(false);
			this.zScale.gameObject.SetActive(false);
		}
		if (Gizmo.currentType == Gizmo.GizmoType.Rotation && Gizmo.isArrowsShowing)
		{
			this.xRot.transform.position = this.center;
			this.yRot.transform.position = this.center;
			this.zRot.transform.position = this.center;
			this.xRot.transform.localScale = Vector3.one * this.scale;
			this.yRot.transform.localScale = Vector3.one * this.scale;
			this.zRot.transform.localScale = Vector3.one * this.scale;
			Vector3 upwards = Game.Instance.cam.transform.position - this.center;
			if (Gizmo.currentMode == Gizmo.GizmoMode.Global)
			{
				this.xRot.transform.rotation = Quaternion.LookRotation(Vector3.right, upwards);
				this.yRot.transform.rotation = Quaternion.LookRotation(Vector3.up, upwards);
				this.zRot.transform.rotation = Quaternion.LookRotation(Vector3.forward, upwards);
			}
			else
			{
				this.xRot.transform.rotation = Quaternion.LookRotation(this.target.transform.right, upwards);
				this.yRot.transform.rotation = Quaternion.LookRotation(this.target.transform.up, upwards);
				this.zRot.transform.rotation = Quaternion.LookRotation(this.target.transform.forward, upwards);
			}
			this.SetRotatorActive(true);
			return;
		}
		this.SetRotatorActive(false);
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x000B8ECF File Offset: 0x000B70CF
	private void SetPositionerActive(bool isActive)
	{
		this.xPos.gameObject.SetActive(isActive);
		this.yPos.gameObject.SetActive(isActive);
		this.zPos.gameObject.SetActive(isActive);
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x000B8F04 File Offset: 0x000B7104
	private void SetRotatorActive(bool isActive)
	{
		bool active = isActive && (!this.mapEditorMode || this.allowFullRotation);
		this.xRot.gameObject.SetActive(active);
		this.yRot.gameObject.SetActive(isActive);
		this.zRot.gameObject.SetActive(active);
	}

	// Token: 0x040016C5 RID: 5829
	public PositionGizmoHandle xPos;

	// Token: 0x040016C6 RID: 5830
	public PositionGizmoHandle yPos;

	// Token: 0x040016C7 RID: 5831
	public PositionGizmoHandle zPos;

	// Token: 0x040016C8 RID: 5832
	public RotationGizmoHandle xRot;

	// Token: 0x040016C9 RID: 5833
	public RotationGizmoHandle yRot;

	// Token: 0x040016CA RID: 5834
	public RotationGizmoHandle zRot;

	// Token: 0x040016CB RID: 5835
	public ScaleGizmoHandle xScale;

	// Token: 0x040016CC RID: 5836
	public ScaleGizmoHandle yScale;

	// Token: 0x040016CD RID: 5837
	public ScaleGizmoHandle zScale;

	// Token: 0x040016CE RID: 5838
	private Transform target;

	// Token: 0x040016CF RID: 5839
	public Action<Transform> OnUpdate;

	// Token: 0x040016D0 RID: 5840
	private const float extra = 0.5f;

	// Token: 0x040016D1 RID: 5841
	private bool mapEditorMode;

	// Token: 0x040016D2 RID: 5842
	private bool allowFullRotation;

	// Token: 0x040016D3 RID: 5843
	private Bounds bounds;

	// Token: 0x040016D8 RID: 5848
	private GameObject gizmoGO;

	// Token: 0x040016DA RID: 5850
	private UIGizmoButtons controls;

	// Token: 0x040016DB RID: 5851
	private Vector3 initialPosition;

	// Token: 0x040016DC RID: 5852
	private Quaternion initialRotation;

	// Token: 0x040016DD RID: 5853
	private Vector3 initialScale;

	// Token: 0x040016DF RID: 5855
	private bool pendingCtrlDupe;

	// Token: 0x040016E0 RID: 5856
	private Quaternion globalRotation = Quaternion.identity;

	// Token: 0x02000B30 RID: 2864
	public enum GizmoType
	{
		// Token: 0x040044DD RID: 17629
		Position,
		// Token: 0x040044DE RID: 17630
		Rotation,
		// Token: 0x040044DF RID: 17631
		Scale
	}

	// Token: 0x02000B31 RID: 2865
	public enum GizmoMode
	{
		// Token: 0x040044E1 RID: 17633
		Local,
		// Token: 0x040044E2 RID: 17634
		Global
	}
}
