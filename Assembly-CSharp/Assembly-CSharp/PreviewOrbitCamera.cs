using System;
using UnityEngine;

// Token: 0x02000600 RID: 1536
public class PreviewOrbitCamera
{
	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x060026D6 RID: 9942 RVA: 0x000E533E File Offset: 0x000E353E
	// (set) Token: 0x060026D7 RID: 9943 RVA: 0x000E5346 File Offset: 0x000E3546
	public bool Active { get; private set; }

	// Token: 0x060026D8 RID: 9944 RVA: 0x000E5350 File Offset: 0x000E3550
	public void Begin()
	{
		if (this.Active)
		{
			return;
		}
		this.camera = Camera.main;
		if (this.camera == null)
		{
			return;
		}
		this.controller = this.camera.GetComponentInParent<CameraController>();
		this.savedParent = this.camera.transform.parent;
		this.savedLocalPosition = this.camera.transform.localPosition;
		this.savedLocalRotation = this.camera.transform.localRotation;
		if (this.controller != null)
		{
			this.controller.enabled = false;
		}
		this.camera.transform.parent = null;
		Entities instance = Entities.Instance;
		if (((instance != null) ? instance.me : null) != null)
		{
			Entities.Instance.me.IsMovementDisabled = true;
		}
		NamePlates.PushHidden();
		this.framed = false;
		this.Active = true;
	}

	// Token: 0x060026D9 RID: 9945 RVA: 0x000E5434 File Offset: 0x000E3634
	public void End()
	{
		this.RestoreModel();
		if (!this.Active)
		{
			return;
		}
		if (this.camera != null)
		{
			this.camera.transform.parent = this.savedParent;
			this.camera.transform.localPosition = this.savedLocalPosition;
			this.camera.transform.localRotation = this.savedLocalRotation;
		}
		if (this.controller != null)
		{
			this.controller.enabled = true;
		}
		Entities instance = Entities.Instance;
		if (((instance != null) ? instance.me : null) != null)
		{
			Entities.Instance.me.IsMovementDisabled = false;
		}
		NamePlates.PopHidden();
		this.Active = false;
	}

	// Token: 0x060026DA RID: 9946 RVA: 0x000E54E9 File Offset: 0x000E36E9
	public void Reframe(bool afterReload = false)
	{
		this.framed = false;
		this.measured = false;
		this.panY = 0f;
		this.waitForReload = afterReload;
		this.sawLoading = false;
		this.waitStart = Time.unscaledTime;
	}

	// Token: 0x060026DB RID: 9947 RVA: 0x000E5520 File Offset: 0x000E3720
	public void Tick(Entity entity, bool pointerOverToolWindow)
	{
		this.ApplyModelSpin(entity);
		if (!this.Active || this.camera == null || entity == null || entity.wrapperTransform == null)
		{
			return;
		}
		if (!this.measured && this.TryMeasureBounds(entity))
		{
			this.measured = true;
			this.framed = false;
			this.focus = Vector3.zero;
		}
		if (!this.measured && !this.framed)
		{
			return;
		}
		if (!this.framed)
		{
			this.yaw = entity.wrapperTransform.eulerAngles.y + 180f;
			this.pitch = 12f;
			this.distance = Mathf.Max(1.5f, this.boundsRadius * 2.4f);
			this.framed = true;
		}
		this.HandleInput(pointerOverToolWindow);
		if (this.AutoSpin)
		{
			this.yaw += 30f * Time.unscaledDeltaTime;
		}
		Vector3 vector = entity.wrapperTransform.TransformPoint(this.focusLocal) + Vector3.up * this.panY;
		this.focus = Vector3.Lerp((this.focus == Vector3.zero) ? vector : this.focus, vector, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
		Quaternion rotation = Quaternion.Euler(this.pitch, this.yaw, 0f);
		this.camera.transform.position = this.focus + rotation * (Vector3.back * this.distance);
		this.camera.transform.rotation = Quaternion.LookRotation(this.focus - this.camera.transform.position, Vector3.up);
	}

	// Token: 0x060026DC RID: 9948 RVA: 0x000E56F4 File Offset: 0x000E38F4
	private void HandleInput(bool pointerOverToolWindow)
	{
		if (Input.GetMouseButtonDown(1) && !pointerOverToolWindow)
		{
			this.dragging = true;
		}
		if (!Input.GetMouseButton(1))
		{
			this.dragging = false;
		}
		if (Input.GetMouseButtonDown(0) && !pointerOverToolWindow)
		{
			this.turning = true;
		}
		if (!Input.GetMouseButton(0))
		{
			this.turning = false;
		}
		if (this.dragging || this.turning)
		{
			this.yaw += Input.GetAxis("Mouse X") * 0.3f * 30f;
		}
		if (this.dragging)
		{
			this.pitch = Mathf.Clamp(this.pitch - Input.GetAxis("Mouse Y") * 0.3f * 30f, -89f, 89f);
		}
		if (Input.GetMouseButtonDown(2) && !pointerOverToolWindow)
		{
			this.panning = true;
		}
		if (!Input.GetMouseButton(2))
		{
			this.panning = false;
		}
		if (this.panning)
		{
			this.panY -= Input.GetAxis("Mouse Y") * this.distance * 0.05f;
		}
		float y = Input.mouseScrollDelta.y;
		if (!pointerOverToolWindow && Mathf.Abs(y) > 0.01f)
		{
			this.distance = Mathf.Clamp(this.distance * (1f - y * 0.15f), 0.6f, 40f);
		}
	}

	// Token: 0x060026DD RID: 9949 RVA: 0x000E5844 File Offset: 0x000E3A44
	private bool TryMeasureBounds(Entity entity)
	{
		AssetController assetController = entity.assetController;
		GameObject gameObject = (assetController != null) ? assetController.currentAsset : null;
		if (assetController != null && !assetController.IsAssetLoadComplete)
		{
			this.sawLoading = true;
			return false;
		}
		if (this.waitForReload && !this.sawLoading && Time.unscaledTime - this.waitStart < 2f)
		{
			return false;
		}
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		this.waitForReload = false;
		bool flag = false;
		Bounds bounds = default(Bounds);
		foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>())
		{
			if (renderer.enabled && !(renderer is ParticleSystemRenderer))
			{
				SkinnedMeshRenderer skinnedMeshRenderer = renderer as SkinnedMeshRenderer;
				Bounds bounds2 = (skinnedMeshRenderer != null && skinnedMeshRenderer.sharedMesh != null) ? PreviewOrbitCamera.TransformBounds(skinnedMeshRenderer.sharedMesh.bounds, skinnedMeshRenderer.transform.localToWorldMatrix) : renderer.bounds;
				if (!flag)
				{
					bounds = bounds2;
					flag = true;
				}
				else
				{
					bounds.Encapsulate(bounds2);
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		Vector3 position = entity.wrapperTransform.position;
		this.focusLocal = entity.wrapperTransform.InverseTransformPoint(new Vector3(position.x, bounds.center.y, position.z));
		this.boundsRadius = Mathf.Clamp(bounds.extents.magnitude, 0.3f, 20f);
		return true;
	}

	// Token: 0x060026DE RID: 9950 RVA: 0x000E59C4 File Offset: 0x000E3BC4
	private static Bounds TransformBounds(Bounds local, Matrix4x4 toWorld)
	{
		Vector3 center = local.center;
		Vector3 extents = local.extents;
		Bounds result = new Bounds(toWorld.MultiplyPoint3x4(center), Vector3.zero);
		for (int i = 0; i < 8; i++)
		{
			Vector3 point = center + new Vector3(((i & 1) == 0) ? (-extents.x) : extents.x, ((i & 2) == 0) ? (-extents.y) : extents.y, ((i & 4) == 0) ? (-extents.z) : extents.z);
			result.Encapsulate(toWorld.MultiplyPoint3x4(point));
		}
		return result;
	}

	// Token: 0x060026DF RID: 9951 RVA: 0x000E5A5C File Offset: 0x000E3C5C
	private void ApplyModelSpin(Entity entity)
	{
		if (entity != this.spunEntity)
		{
			this.RestoreModel();
		}
		Transform transform = (entity != null) ? entity.wrapperTransform : null;
		if (transform == null)
		{
			return;
		}
		if (Mathf.Approximately(this.ModelSpin, 0f))
		{
			this.RestoreModel();
			return;
		}
		if (this.spunEntity == null)
		{
			this.spunEntity = entity;
			this.spinBaseRotation = transform.rotation;
		}
		transform.rotation = this.spinBaseRotation * Quaternion.Euler(0f, this.ModelSpin, 0f);
	}

	// Token: 0x060026E0 RID: 9952 RVA: 0x000E5AEC File Offset: 0x000E3CEC
	private void RestoreModel()
	{
		if (this.spunEntity != null && this.spunEntity.wrapperTransform != null)
		{
			this.spunEntity.wrapperTransform.rotation = this.spinBaseRotation;
		}
		this.spunEntity = null;
	}

	// Token: 0x040024B5 RID: 9397
	public bool AutoSpin;

	// Token: 0x040024B6 RID: 9398
	public float ModelSpin;

	// Token: 0x040024B7 RID: 9399
	private const float AutoSpinSpeed = 30f;

	// Token: 0x040024B8 RID: 9400
	private const float OrbitSpeed = 0.3f;

	// Token: 0x040024B9 RID: 9401
	private const float ZoomSpeed = 0.15f;

	// Token: 0x040024BA RID: 9402
	private const float PanSpeed = 0.05f;

	// Token: 0x040024BB RID: 9403
	private Camera camera;

	// Token: 0x040024BC RID: 9404
	private CameraController controller;

	// Token: 0x040024BD RID: 9405
	private Transform savedParent;

	// Token: 0x040024BE RID: 9406
	private Vector3 savedLocalPosition;

	// Token: 0x040024BF RID: 9407
	private Quaternion savedLocalRotation;

	// Token: 0x040024C0 RID: 9408
	private float yaw;

	// Token: 0x040024C1 RID: 9409
	private float pitch = 12f;

	// Token: 0x040024C2 RID: 9410
	private float distance = 4f;

	// Token: 0x040024C3 RID: 9411
	private bool framed;

	// Token: 0x040024C4 RID: 9412
	private Vector3 focus;

	// Token: 0x040024C5 RID: 9413
	private Vector3 focusLocal = Vector3.up;

	// Token: 0x040024C6 RID: 9414
	private float boundsRadius = 1f;

	// Token: 0x040024C7 RID: 9415
	private bool measured;

	// Token: 0x040024C8 RID: 9416
	private bool dragging;

	// Token: 0x040024C9 RID: 9417
	private bool turning;

	// Token: 0x040024CA RID: 9418
	private bool panning;

	// Token: 0x040024CB RID: 9419
	private const float MaxPitch = 89f;

	// Token: 0x040024CC RID: 9420
	private float panY;

	// Token: 0x040024CD RID: 9421
	private const float ReloadWaitTimeout = 2f;

	// Token: 0x040024CE RID: 9422
	private bool waitForReload;

	// Token: 0x040024CF RID: 9423
	private bool sawLoading;

	// Token: 0x040024D0 RID: 9424
	private float waitStart;

	// Token: 0x040024D1 RID: 9425
	private Entity spunEntity;

	// Token: 0x040024D2 RID: 9426
	private Quaternion spinBaseRotation;

	// Token: 0x040024D3 RID: 9427
	public const string ControlsHelp = "<b>Orbit cam</b> (mouse outside the editor window)\nLeft-drag: turn around the character\nRight-drag: orbit all the way around (over the top and underneath)\nScroll: zoom in / out\nMiddle-drag: move the view up / down\nAuto-spin: orbit slowly on its own\nSpin slider: turn the character itself (preview only)\nReset view: re-center the camera and spin\nUntick Orbit cam to get the normal game camera back.";
}
