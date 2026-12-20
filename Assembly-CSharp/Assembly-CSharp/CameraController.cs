using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

// Token: 0x02000271 RID: 625
public class CameraController : MonoBehaviour
{
	// Token: 0x17000249 RID: 585
	// (get) Token: 0x060010C4 RID: 4292 RVA: 0x00061F76 File Offset: 0x00060176
	// (set) Token: 0x060010C5 RID: 4293 RVA: 0x00061F7E File Offset: 0x0006017E
	public bool lockedOnTarget { get; private set; }

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x060010C6 RID: 4294 RVA: 0x00061F87 File Offset: 0x00060187
	private Camera Cam
	{
		get
		{
			if (this.cam == null)
			{
				this.cam = base.GetComponentInChildren<Camera>();
			}
			return this.cam;
		}
	}

	// Token: 0x14000018 RID: 24
	// (add) Token: 0x060010C7 RID: 4295 RVA: 0x00061FAC File Offset: 0x000601AC
	// (remove) Token: 0x060010C8 RID: 4296 RVA: 0x00061FE4 File Offset: 0x000601E4
	public event Action CameraMoved;

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x060010C9 RID: 4297 RVA: 0x00062019 File Offset: 0x00060219
	public bool IsSpectating
	{
		get
		{
			return this.spectating;
		}
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x00062024 File Offset: 0x00060224
	public void Awake()
	{
		this.UpdateSettings();
		SettingsManager.CameraSettingUpdated += this.UpdateSettings;
		SettingsManager.BloomUpdated += this.SetBloom;
		SettingsManager.DepthOfFieldUpdated += this.SetDepthOfField;
		this.currentShakeRoutine = null;
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x00062071 File Offset: 0x00060271
	public void OnDestroy()
	{
		SettingsManager.CameraSettingUpdated -= this.UpdateSettings;
		SettingsManager.BloomUpdated -= this.SetBloom;
		SettingsManager.DepthOfFieldUpdated -= this.SetDepthOfField;
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x000620A6 File Offset: 0x000602A6
	public void OnDisable()
	{
		if (!SettingsManager.IsFullScreen)
		{
			Cursor.lockState = CursorLockMode.None;
		}
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x000620B8 File Offset: 0x000602B8
	public void Update()
	{
		if (this.camTransform == null)
		{
			return;
		}
		this.UpdateSpectateBlend();
		this.UpdateZoom();
		this.UpdateMouseCamera();
		this.PanTowardsTarget();
		if (!SettingsManager.FreeCamera)
		{
			this.RecenterCamera();
		}
		this.DetectCollisions();
		this.lastFramePosition = this.camTransform.position;
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x00062118 File Offset: 0x00060318
	public void Init(Transform target)
	{
		this.movementController = target.GetComponent<OmniMovementController>();
		this.camTransform = base.transform;
		this.targetTransform = target;
		base.transform.SetParent(target, false);
		this.lastFramePosition = this.camTransform.position;
		this.SetBloom(SettingsManager.UseBloom);
		this.SetDepthOfField(SettingsManager.UseDepthOfField);
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x00062184 File Offset: 0x00060384
	public void BeginSpectate()
	{
		if (this.spectating || this.camTransform == null)
		{
			return;
		}
		this.spectating = true;
		this.spectateParked = true;
		this.spectateHome = base.transform.parent;
		this.spectateFramingPos = base.transform.localPosition;
		this.spectateFramingRot = base.transform.localRotation;
		this.spectateBlend = 1f;
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x000621F4 File Offset: 0x000603F4
	public void SetSpectateTarget(Transform target)
	{
		if (!this.spectating || this.camTransform == null)
		{
			return;
		}
		Transform transform = (target != null) ? target : this.spectateHome;
		if (transform == null)
		{
			return;
		}
		this.RememberSpectateFraming();
		base.transform.SetParent(transform, true);
		this.targetTransform = transform;
		this.spectateParked = (target == null);
		if (target != null)
		{
			this.spectateBlendFromPos = base.transform.localPosition;
			this.spectateBlendFromRot = base.transform.localRotation;
			this.spectateBlend = 0f;
		}
		else
		{
			this.spectateBlend = 1f;
		}
		this.lastFramePosition = this.camTransform.position;
	}

	// Token: 0x060010D1 RID: 4305 RVA: 0x000622B0 File Offset: 0x000604B0
	public void EndSpectate()
	{
		if (!this.spectating)
		{
			return;
		}
		this.RememberSpectateFraming();
		this.spectating = false;
		this.spectateParked = false;
		this.spectateBlend = 1f;
		Transform transform = this.spectateHome;
		if (transform == null && Entities.Instance != null && Entities.Instance.me != null && Entities.Instance.me.wrapper != null)
		{
			transform = Entities.Instance.me.wrapper.transform;
		}
		this.spectateHome = null;
		if (transform != null)
		{
			base.transform.SetParent(transform, false);
			base.transform.localPosition = this.spectateFramingPos;
			base.transform.localRotation = this.spectateFramingRot;
			this.targetTransform = transform;
			this.lastFramePosition = this.camTransform.position;
		}
	}

	// Token: 0x060010D2 RID: 4306 RVA: 0x0006238C File Offset: 0x0006058C
	private void RememberSpectateFraming()
	{
		if (this.spectating && !this.spectateParked && this.spectateBlend >= 1f)
		{
			this.spectateFramingPos = base.transform.localPosition;
			this.spectateFramingRot = base.transform.localRotation;
		}
	}

	// Token: 0x060010D3 RID: 4307 RVA: 0x000623D8 File Offset: 0x000605D8
	private void UpdateSpectateBlend()
	{
		if (!this.spectating || this.spectateParked || this.spectateBlend >= 1f)
		{
			return;
		}
		this.spectateBlend = Mathf.Min(1f, this.spectateBlend + Time.deltaTime / 0.5f);
		float t = this.spectateBlend * this.spectateBlend * (3f - 2f * this.spectateBlend);
		base.transform.localPosition = Vector3.Lerp(this.spectateBlendFromPos, this.spectateFramingPos, t);
		base.transform.localRotation = Quaternion.Slerp(this.spectateBlendFromRot, this.spectateFramingRot, t);
		this.lastFramePosition = this.camTransform.position;
	}

	// Token: 0x060010D4 RID: 4308 RVA: 0x00062494 File Offset: 0x00060694
	private void UpdateSettings()
	{
		this.Cam.fieldOfView = SettingsManager.FieldOfView;
		this.InvertX = (SettingsManager.InvertX ? -1 : 1);
		this.InvertY = (SettingsManager.InvertY ? 1 : -1);
		this.cameraDistanceTarget = SettingsManager.CameraZoomDistance;
		if (Platform.IsDesktop)
		{
			this.cameraDeltaDivisor = 1.1f;
			return;
		}
		if (!Platform.IsEditor && Platform.IsIOS)
		{
			this.cameraDeltaDivisor = 2f;
			return;
		}
		if (!Platform.IsEditor && Platform.IsAndroid)
		{
			this.cameraDeltaDivisor = 1.2f;
		}
	}

	// Token: 0x060010D5 RID: 4309 RVA: 0x00062538 File Offset: 0x00060738
	public void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			if (UICamera.isOverUI)
			{
				return;
			}
			this.touchID = UICamera.currentTouchID;
			this.totalDrag = 0f;
			if (UICamera.currentScheme != UICamera.ControlScheme.Mouse)
			{
				return;
			}
			if (this.touchID == -1)
			{
				this.leftMouseDrag = true;
				return;
			}
			if (this.touchID == -2)
			{
				this.rightMouseDrag = true;
				return;
			}
		}
		else
		{
			if (this.touchID != UICamera.currentTouchID)
			{
				return;
			}
			this.touchID = int.MinValue;
			if (this.totalDrag > 50f && this.CameraMoved != null)
			{
				this.CameraMoved();
			}
		}
	}

	// Token: 0x060010D6 RID: 4310 RVA: 0x000625CC File Offset: 0x000607CC
	public void OnDrag(Vector2 delta)
	{
		if (this.touchID != UICamera.currentTouchID || UICamera.currentScheme == UICamera.ControlScheme.Mouse || this.isPinchZooming)
		{
			return;
		}
		delta /= this.cameraDeltaDivisor;
		this.Deg = Vector2.Lerp(this.Deg, delta * SettingsManager.CameraSpeed, 0.5f);
		if (this.movementController != null && this.movementController.IsMoving())
		{
			this.Deg.y = this.Deg.y / 3f;
		}
		this.Drag(this.Deg * Time.deltaTime);
	}

	// Token: 0x060010D7 RID: 4311 RVA: 0x00062670 File Offset: 0x00060870
	private void Drag(Vector2 delta)
	{
		if (!base.enabled)
		{
			return;
		}
		this.panToTarget = false;
		delta.x *= (float)this.InvertX;
		delta.y *= (float)this.InvertY;
		this.RotateHorizontal(delta.x);
		this.RotateVertical(delta.y);
		this.totalDrag += delta.magnitude;
	}

	// Token: 0x060010D8 RID: 4312 RVA: 0x000626DD File Offset: 0x000608DD
	public void SetDepthOfField(bool value)
	{
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x000626E0 File Offset: 0x000608E0
	public void SetBloom(bool value)
	{
		this.bloom = this.Cam.gameObject.GetComponent<Bloom>();
		if (this.bloom == null)
		{
			return;
		}
		this.isBloomOn = value;
		if (value)
		{
			this.bloom.bloomIntensity = ((Game.Instance.CurrentCell != null) ? Game.Instance.CurrentCell.intensity : 1f);
			if (this.bloom.bloomIntensity < 1f)
			{
				this.bloom.bloomIntensity = 1f;
			}
			this.bloom.enabled = true;
			return;
		}
		this.bloom.enabled = false;
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x0006278A File Offset: 0x0006098A
	public void ApplyAdditivePivotOffset(Vector3 offset)
	{
		base.transform.Translate(offset, Space.Self);
		this.MoveInFrontOfObjects();
		this.lastFramePosition = this.camTransform.position;
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x000627B0 File Offset: 0x000609B0
	public void Reset()
	{
		this.camTransform.localPosition = this.cameraOffset;
		this.camTransform.LookAt(this.targetTransform.TransformPoint(this.pivotOffset));
		this.camTransform.Translate(0f, 0f, (this.camTransform.position - this.targetTransform.TransformPoint(this.pivotOffset)).magnitude - this.cameraDistanceCurrent);
		this.MoveInFrontOfObjects();
		this.lastFramePosition = this.camTransform.position;
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x00062848 File Offset: 0x00060A48
	public void ResetToFront()
	{
		this.camTransform.localPosition = this.cameraOffset;
		this.camTransform.LookAt(this.targetTransform.TransformPoint(this.pivotOffset));
		this.RotateHorizontal(180f);
		this.camTransform.Translate(0f, 0f, (this.camTransform.position - this.targetTransform.TransformPoint(this.pivotOffset)).magnitude - this.cameraDistanceCurrent);
		this.MoveInFrontOfObjects();
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x000628D8 File Offset: 0x00060AD8
	private void DetectCollisions()
	{
		Vector3 direction = this.camTransform.position - this.lastFramePosition;
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(this.lastFramePosition, direction), out raycastHit, direction.magnitude + 0.25f, Layers.MASK_CAMERACOLLISION))
		{
			this.MoveInFrontOfObjects();
		}
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x0006292C File Offset: 0x00060B2C
	public void MoveInFrontOfObjects()
	{
		float num = this.cameraDistanceTarget + 0.25f;
		Vector3 vector = this.targetTransform.TransformPoint(this.pivotOffset);
		RaycastHit raycastHit;
		if (!Physics.Raycast(new Ray(vector, this.camTransform.position - vector), out raycastHit, num, Layers.MASK_CAMERACOLLISION))
		{
			return;
		}
		num = raycastHit.distance - 0.25f;
		num = Math.Min(num, this.cameraDistanceTarget);
		this.camTransform.Translate(0f, 0f, this.cameraDistanceCurrent - num);
		this.cameraDistanceCurrent = num;
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x000629BE File Offset: 0x00060BBE
	private void UpdateZoom()
	{
		this.DetectPinchToZoom();
		this.DetectScrollWheelZoom();
		this.MoveTowardTargetZoom();
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x000629D4 File Offset: 0x00060BD4
	private void DetectScrollWheelZoom()
	{
		if (UICamera.currentScheme != UICamera.ControlScheme.Mouse || UICamera.isOverUI || !InputManager.IsMouseInWindow() || !SettingsManager.IsCameraZoomEnabled || Input.GetKey(KeyCode.LeftControl))
		{
			return;
		}
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			this.ZoomInStep();
			return;
		}
		if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			this.ZoomOutStep();
		}
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x00062A40 File Offset: 0x00060C40
	private void DetectPinchToZoom()
	{
		IDraggable draggable = Game.Instance.CurrentInteractable as IDraggable;
		if (UIGame.ControlScheme != ControlScheme.HANDHELD || Input.touchCount < 2 || UICamera.isOverUI || !SettingsManager.IsCameraZoomEnabled || UIGame.JSDelta != Vector2.zero || (draggable != null && draggable.IsDraggable(null)))
		{
			this.isPinchZooming = false;
			return;
		}
		Touch touch = Input.GetTouch(0);
		Touch touch2 = Input.GetTouch(1);
		Vector2 a = touch.position - touch.deltaPosition;
		Vector2 b = touch2.position - touch2.deltaPosition;
		float magnitude = (a - b).magnitude;
		float magnitude2 = (touch.position - touch2.position).magnitude;
		float num = magnitude - magnitude2;
		this.UpdateCameraDistance(SettingsManager.ZoomSpeed * num * 0.05f);
		this.isPinchZooming = true;
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x00062B2C File Offset: 0x00060D2C
	public void ZoomInStep()
	{
		this.UpdateCameraDistance(-SettingsManager.ZoomSpeed * 0.5f);
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x00062B45 File Offset: 0x00060D45
	public void ZoomOutStep()
	{
		this.UpdateCameraDistance(SettingsManager.ZoomSpeed * 0.5f);
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x00062B5D File Offset: 0x00060D5D
	private void UpdateCameraDistance(float delta)
	{
		this.cameraDistanceTarget += delta;
		this.cameraDistanceTarget = Mathf.Clamp(this.cameraDistanceTarget, this.CameraDistanceMin, this.CameraDistanceMax);
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00062B8A File Offset: 0x00060D8A
	private float GetCameraDistancePercent()
	{
		return this.cameraDistanceTarget / this.CameraDistanceMax;
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x00062B9C File Offset: 0x00060D9C
	private void MoveTowardTargetZoom()
	{
		if (Mathf.Abs(this.cameraDistanceTarget - this.cameraDistanceCurrent) <= 0.25f && this.cameraDistanceTarget > 2f)
		{
			this.SaveZoomSetting();
			return;
		}
		float z = (this.cameraDistanceCurrent - this.cameraDistanceTarget) * Mathf.Clamp01(5f * Time.deltaTime);
		this.camTransform.Translate(0f, 0f, z);
		this.cameraDistanceCurrent = (this.camTransform.position - this.targetTransform.TransformPoint(this.pivotOffset)).magnitude;
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x00062C3A File Offset: 0x00060E3A
	private void SaveZoomSetting()
	{
		if (SettingsManager.CameraZoomDistance == this.cameraDistanceTarget)
		{
			return;
		}
		SettingsManager.CameraZoomDistance.Set(this.cameraDistanceTarget, true, true, true);
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x00062C62 File Offset: 0x00060E62
	private void OnApplicationFocus(bool hasFocus)
	{
		this.leftMouseDrag = false;
		this.rightMouseDrag = false;
		this.touchID = int.MinValue;
		this.Deg = Vector2.zero;
		if (hasFocus)
		{
			this._skipMouseDeltaOneFrame = true;
		}
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x00062C94 File Offset: 0x00060E94
	private void UpdateMouseCamera()
	{
		if (UICamera.currentScheme != UICamera.ControlScheme.Mouse)
		{
			return;
		}
		if (!Application.isFocused)
		{
			return;
		}
		if (this._skipMouseDeltaOneFrame)
		{
			this._skipMouseDeltaOneFrame = false;
			return;
		}
		if (this.leftMouseDrag && !Input.GetMouseButton(0))
		{
			this.leftMouseDrag = false;
		}
		if (this.rightMouseDrag && !Input.GetMouseButton(1))
		{
			this.rightMouseDrag = false;
		}
		if (this.leftMouseDrag || this.rightMouseDrag)
		{
			float axis = Input.GetAxis("Mouse X");
			float axis2 = Input.GetAxis("Mouse Y");
			Vector2 a = new Vector2(axis, axis2);
			this.Deg = a * SettingsManager.CameraSpeed;
			this.Drag(this.Deg);
			Cursor.lockState = CursorLockMode.Confined;
			return;
		}
		if (!SettingsManager.IsFullScreen)
		{
			Cursor.lockState = CursorLockMode.None;
		}
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x00062D54 File Offset: 0x00060F54
	public void ResetTargetLock()
	{
		this.panToTarget = true;
		this.lockedOnTarget = false;
		this.startPanAngle = 0f;
		this.panTime = 0f;
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x00062D7C File Offset: 0x00060F7C
	private void PanTowardsTarget()
	{
		if (!SettingsManager.TargetCameraLock)
		{
			return;
		}
		if (this.movementController == null)
		{
			return;
		}
		if (!this.panToTarget || this.touchID != -2147483648 || this.movementController.State.IsRotating())
		{
			this.lockedOnTarget = false;
			this.startPanAngle = 0f;
			return;
		}
		Entity me = Entities.Instance.me;
		if (me == null || me.OwnsMachine || me.TargetTransform == null || me.visualState == Entity.State.Dead)
		{
			return;
		}
		Vector3 from = me.position - this.camTransform.position;
		Vector3 to = me.TargetTransform.position - me.position;
		from.y = 0f;
		to.y = 0f;
		if (to.magnitude > Game.Max_Click_Distance)
		{
			return;
		}
		if (to.magnitude < 0.75f)
		{
			this.panToTarget = false;
			return;
		}
		float num = Vector3.SignedAngle(from, to, Vector3.up);
		if (this.lockedOnTarget)
		{
			this.RotateHorizontal(num);
			return;
		}
		if (this.startPanAngle == 0f)
		{
			this.startPanAngle = num;
			this.panTime = 0f;
		}
		float panPercent = this.GetPanPercent();
		float num2 = Mathf.Lerp(0f, this.startPanAngle, panPercent);
		float num3 = this.startPanAngle - num;
		float deg = num2 - num3;
		this.RotateHorizontal(deg);
		this.panTime += Time.deltaTime;
		if (panPercent >= 1f)
		{
			this.lockedOnTarget = true;
		}
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x00062F08 File Offset: 0x00061108
	private float GetPanPercent()
	{
		float num = Mathf.Clamp(Mathf.Abs(this.startPanAngle) / 180f, 0.2f, 0.5f);
		float num2 = Mathf.Clamp01(this.panTime / num);
		return num2 * num2 * num2 * (num2 * (6f * num2 - 15f) + 10f);
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x00062F61 File Offset: 0x00061161
	private void RecenterCamera()
	{
		if (this.movementController == null)
		{
			return;
		}
		if (this.touchID != -2147483648 || !this.movementController.IsMoving())
		{
			return;
		}
		this.HorizontalRecenter();
		this.VerticalRecenter();
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x00062F9C File Offset: 0x0006119C
	private void HorizontalRecenter()
	{
		float num = this.camTransform.localEulerAngles.y;
		if (num > 180f)
		{
			num -= 360f;
		}
		if ((double)Mathf.Abs(num) > 0.5)
		{
			this.RotateHorizontal(-num * 5f * Time.deltaTime);
		}
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x00062FF0 File Offset: 0x000611F0
	private void VerticalRecenter()
	{
		float num = this.camTransform.localEulerAngles.x;
		if (num > 180f)
		{
			num -= 360f;
		}
		if (num > 35f)
		{
			this.RotateVertical((-num + 35f) * 4f * Time.deltaTime);
			if (this.camTransform.localEulerAngles.x < 35.3f)
			{
				this.RotateVertical(-0.1f);
				return;
			}
		}
		else if (num < 0f)
		{
			this.RotateVertical((0f - num) * 2f * Time.deltaTime);
			if (this.camTransform.localEulerAngles.x > -0.3f)
			{
				this.RotateVertical(0.1f);
			}
		}
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x000630A6 File Offset: 0x000612A6
	public void RotateHorizontal(float deg)
	{
		this.camTransform.RotateAround(this.targetTransform.TransformPoint(this.pivotOffset), this.targetTransform.up, deg);
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x000630D0 File Offset: 0x000612D0
	public void RotateVertical(float degrees)
	{
		Vector3 eulerAngles = this.camTransform.localRotation.eulerAngles;
		if (eulerAngles.x > 180f)
		{
			eulerAngles.x -= 360f;
		}
		if (eulerAngles.x + degrees > 80f)
		{
			degrees = 80f - eulerAngles.x;
		}
		else if (eulerAngles.x + degrees < -60f)
		{
			degrees = -60f - eulerAngles.x;
		}
		this.camTransform.RotateAround(this.targetTransform.TransformPoint(this.pivotOffset), this.camTransform.right, degrees);
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x00063178 File Offset: 0x00061378
	public void SetupCellCamera(float minDistance, float maxDistance, float intensity, float focalLength, float focalSize, float aperture)
	{
		if (this.CameraDistanceMin.ApproximatelyEquals(0.7f) && this.CameraDistanceMax.ApproximatelyEquals(22f))
		{
			this.cameraDistanceUser = this.cameraDistanceTarget;
		}
		this.CameraDistanceMax = ((maxDistance > 0f) ? maxDistance : 22f);
		this.CameraDistanceMin = ((minDistance > 0f) ? minDistance : 0.7f);
		if (this.CameraDistanceMax < this.CameraDistanceMin)
		{
			this.CameraDistanceMax = this.CameraDistanceMin;
		}
		this.cameraDistanceTarget = Mathf.Clamp(this.cameraDistanceUser, this.CameraDistanceMin, this.CameraDistanceMax);
		this.cameraDistanceCurrent = this.cameraDistanceTarget;
		this.Reset();
		if (this.bloom != null)
		{
			this.bloom.bloomIntensity = intensity;
			if (this.bloom.bloomIntensity < 1f)
			{
				this.bloom.bloomIntensity = 1f;
			}
		}
		if (this.dof != null)
		{
			this.dof.focalLength = focalLength;
			this.dof.focalSize = focalSize;
			this.dof.aperture = aperture;
		}
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x0006329C File Offset: 0x0006149C
	public void SetupCellParticles(Transform t, bool onstart)
	{
		if (t == null)
		{
			return;
		}
		this.ParticleGO = t.gameObject;
		this.ParticleGO.transform.SetParent(base.transform, false);
		this.ParticleGO.transform.localPosition = Vector3.zero;
		this.ParticleGO.transform.localEulerAngles = Vector3.zero;
		t.gameObject.SetActive(onstart);
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0006330C File Offset: 0x0006150C
	public void Clear()
	{
		Util.SafeDestroy(this.ParticleGO);
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0006331C File Offset: 0x0006151C
	public void PlayCameraShake(List<SpellCamShake> camShakes, SpellCamShake.Trigger trigger, SpellCamShake.Target target, float duration = 0.1f)
	{
		SpellCamShake spellCamShake = camShakes.FirstOrDefault((SpellCamShake shake) => shake.trigger == trigger && shake.target == target);
		if (spellCamShake == null)
		{
			return;
		}
		float multiplier = spellCamShake.multiplier;
		if (trigger == SpellCamShake.Trigger.Impact)
		{
			SpellCamShake.Target target2 = target;
		}
		this.PlayCameraShake(spellCamShake.style, multiplier, duration);
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x0006337C File Offset: 0x0006157C
	public void PlayCameraShake(SpellCamShake.Style shakeStyle, float shakeMultiplier = 1f, float duration = 0.1f)
	{
		if (shakeStyle == SpellCamShake.Style.None || shakeMultiplier <= 0f || duration <= 0f || SettingsManager.CameraShake <= 0f)
		{
			return;
		}
		if (this.currentShakeRoutine != null)
		{
			base.StopCoroutine(this.currentShakeRoutine);
		}
		Vector3 vector = Vector3.zero;
		float num = 0.1f * shakeMultiplier * SettingsManager.CameraShake * this.GetCameraDistancePercent();
		if (num <= 0f)
		{
			return;
		}
		switch (shakeStyle)
		{
		case SpellCamShake.Style.Random:
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			vector = base.transform.TransformVector(insideUnitCircle).normalized;
			this.currentShakeRoutine = this.CameraBobRoutine(vector * num, duration);
			base.StartCoroutine(this.currentShakeRoutine);
			return;
		}
		case SpellCamShake.Style.WeaponFollow:
			vector = Entities.Instance.me.GetWeaponDirection();
			vector.z = 0f;
			vector = base.transform.TransformVector(vector).normalized;
			this.currentShakeRoutine = this.CameraBobRoutine(vector * num, duration);
			base.StartCoroutine(this.currentShakeRoutine);
			return;
		case SpellCamShake.Style.Jitter:
		{
			Vector2 insideUnitCircle2 = UnityEngine.Random.insideUnitCircle;
			vector = base.transform.TransformVector(insideUnitCircle2).normalized;
			this.currentShakeRoutine = this.CameraJitterRoutine(vector * num, 0.1f);
			base.StartCoroutine(this.currentShakeRoutine);
			return;
		}
		case SpellCamShake.Style.Rotate:
			this.currentShakeRoutine = this.CameraRotateRoutine(num, duration);
			base.StartCoroutine(this.currentShakeRoutine);
			return;
		default:
			return;
		}
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x000634FD File Offset: 0x000616FD
	private IEnumerator CameraRotateRoutine(float magnitude, float duration)
	{
		iTween.ShakeRotation(this.Cam.gameObject, iTween.Hash(new object[]
		{
			"islocal",
			true,
			"amount",
			new Vector3(0f, 0f, magnitude * 4f),
			"time",
			duration
		}));
		yield break;
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x0006351A File Offset: 0x0006171A
	private IEnumerator CameraJitterRoutine(Vector3 jitterDirection, float duration)
	{
		if (jitterDirection == Vector3.zero || duration <= 0f)
		{
			yield break;
		}
		float jitterDuration = duration / 3f;
		int num;
		for (int currentJitter = 1; currentJitter <= 3; currentJitter = num + 1)
		{
			yield return base.StartCoroutine(this.CameraBobRoutine(jitterDirection, jitterDuration));
			jitterDirection *= -1f;
			num = currentJitter;
		}
		yield break;
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x00063537 File Offset: 0x00061737
	private IEnumerator CameraBobRoutine(Vector3 bobDirection, float duration)
	{
		if (bobDirection == Vector3.zero || duration <= 0f)
		{
			yield break;
		}
		float bobOutDuration = duration / 5f;
		float bobBackDuration = duration - bobOutDuration;
		Vector3 targetPos = this.targetTransform.TransformPoint(this.pivotOffset) + bobDirection;
		Vector3 currentOffset = Vector3.zero;
		Vector3 worldPosition = Vector3.zero;
		Vector3 dampVelocity = Vector3.zero;
		float startTime = GameTime.realtimeSinceServerStartup;
		while (GameTime.realtimeSinceServerStartup - startTime <= bobOutDuration)
		{
			worldPosition = Vector3.SmoothDamp(this.targetTransform.TransformPoint(this.pivotOffset) + currentOffset, targetPos, ref dampVelocity, bobOutDuration);
			this.camTransform.LookAt(worldPosition);
			currentOffset = bobDirection * (GameTime.realtimeSinceServerStartup - startTime) / bobOutDuration;
			yield return null;
		}
		startTime = GameTime.realtimeSinceServerStartup;
		dampVelocity = Vector3.zero;
		while (GameTime.realtimeSinceServerStartup - startTime <= bobBackDuration)
		{
			worldPosition = Vector3.SmoothDamp(this.targetTransform.TransformPoint(this.pivotOffset) + currentOffset, this.targetTransform.TransformPoint(this.pivotOffset), ref dampVelocity, bobBackDuration);
			this.camTransform.LookAt(worldPosition);
			currentOffset = bobDirection * (1f - (GameTime.realtimeSinceServerStartup - startTime) / bobBackDuration);
			yield return null;
		}
		this.camTransform.LookAt(this.targetTransform.TransformPoint(this.pivotOffset));
		yield break;
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x00063554 File Offset: 0x00061754
	public void DisableCamera()
	{
		this.cam.gameObject.SetActive(false);
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00063567 File Offset: 0x00061767
	public void EnableCamera()
	{
		this.cam.gameObject.SetActive(true);
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0006357C File Offset: 0x0006177C
	public void AlignCameraControllerToDynamicCamera()
	{
		Vector3 position = this.cam.transform.position;
		Vector3 dynamicCameraPosition = Entities.Instance.me.entitycontroller.GetDynamicCameraPosition();
		Vector3 vector = position - this.targetTransform.position;
		Vector3 vector2 = dynamicCameraPosition - this.targetTransform.position;
		vector = new Vector3(vector.x, 0f, vector.z);
		vector2 = new Vector3(vector2.x, 0f, vector2.z);
		vector.Normalize();
		vector2.Normalize();
		float deg = Vector3.Angle(vector, vector2);
		this.RotateHorizontal(deg);
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0006361E File Offset: 0x0006181E
	public IEnumerator UpdateDuringEmoteWithDynamicCamera()
	{
		this.isDynamicCameraActive = true;
		while (!this.isPinchZooming && !this.leftMouseDrag && !this.rightMouseDrag)
		{
			yield return new WaitForEndOfFrame();
		}
		this.AlignCameraControllerToDynamicCamera();
		Entities.Instance.me.entitycontroller.DisableDynamicCamera();
		yield break;
	}

	// Token: 0x04000C65 RID: 3173
	private const float CAMERA_DISTANCE_MAX = 22f;

	// Token: 0x04000C66 RID: 3174
	private const float CAMERA_DISTANCE_MIN = 0.7f;

	// Token: 0x04000C67 RID: 3175
	private const float Camera_Collision_Buffer = 0.25f;

	// Token: 0x04000C68 RID: 3176
	public const float Default_Camera_Bob_Magnitude = 0.1f;

	// Token: 0x04000C69 RID: 3177
	public const float Default_Camera_Bob_Duration = 0.1f;

	// Token: 0x04000C6A RID: 3178
	private const float Camera_Fast_Zoom_Speed = 30f;

	// Token: 0x04000C6B RID: 3179
	private const float Camera_Normal_Zoom_Speed = 5f;

	// Token: 0x04000C6C RID: 3180
	private const float Recenter_Max_Angle = 35f;

	// Token: 0x04000C6D RID: 3181
	private const float Recenter_Min_Angle = 0f;

	// Token: 0x04000C6E RID: 3182
	private const float Pan_Angle_Per_Second = 180f;

	// Token: 0x04000C6F RID: 3183
	public bool panToTarget = true;

	// Token: 0x04000C71 RID: 3185
	private float panTime;

	// Token: 0x04000C72 RID: 3186
	private float startPanAngle;

	// Token: 0x04000C73 RID: 3187
	public float cameraDistanceTarget = 6f;

	// Token: 0x04000C74 RID: 3188
	public float cameraDistanceCurrent = 6f;

	// Token: 0x04000C75 RID: 3189
	public float cameraDistanceUser = 6f;

	// Token: 0x04000C76 RID: 3190
	public float CameraDistanceMax = 22f;

	// Token: 0x04000C77 RID: 3191
	public float CameraDistanceMin = 0.7f;

	// Token: 0x04000C78 RID: 3192
	private float cameraDeltaDivisor = 1f;

	// Token: 0x04000C79 RID: 3193
	private bool isBloomOn;

	// Token: 0x04000C7A RID: 3194
	private bool isDepthOfFieldOn;

	// Token: 0x04000C7B RID: 3195
	private Transform camTransform;

	// Token: 0x04000C7C RID: 3196
	private Transform targetTransform;

	// Token: 0x04000C7D RID: 3197
	private Vector3 cameraOffset = new Vector3(0f, 2.58f, -6.2f);

	// Token: 0x04000C7E RID: 3198
	public Vector3 pivotOffset = new Vector3(0f, 1.74f, 0f);

	// Token: 0x04000C7F RID: 3199
	private const float MIN_Y = -60f;

	// Token: 0x04000C80 RID: 3200
	private const float MAX_Y = 80f;

	// Token: 0x04000C81 RID: 3201
	private int touchID = int.MinValue;

	// Token: 0x04000C82 RID: 3202
	private float totalDrag;

	// Token: 0x04000C83 RID: 3203
	private bool leftMouseDrag;

	// Token: 0x04000C84 RID: 3204
	private bool rightMouseDrag;

	// Token: 0x04000C85 RID: 3205
	private Vector2 Deg;

	// Token: 0x04000C86 RID: 3206
	private Vector3 lastFramePosition;

	// Token: 0x04000C87 RID: 3207
	private OmniMovementController movementController;

	// Token: 0x04000C88 RID: 3208
	private bool isPinchZooming;

	// Token: 0x04000C89 RID: 3209
	private bool isDynamicCameraActive;

	// Token: 0x04000C8A RID: 3210
	private Camera cam;

	// Token: 0x04000C8B RID: 3211
	private DepthOfField dof;

	// Token: 0x04000C8C RID: 3212
	private Bloom bloom;

	// Token: 0x04000C8E RID: 3214
	private IEnumerator currentShakeRoutine;

	// Token: 0x04000C8F RID: 3215
	private int InvertX = 1;

	// Token: 0x04000C90 RID: 3216
	private int InvertY = -1;

	// Token: 0x04000C91 RID: 3217
	private GameObject ParticleGO;

	// Token: 0x04000C92 RID: 3218
	private const float Spectate_Blend_Seconds = 0.5f;

	// Token: 0x04000C93 RID: 3219
	private bool spectating;

	// Token: 0x04000C94 RID: 3220
	private bool spectateParked;

	// Token: 0x04000C95 RID: 3221
	private Transform spectateHome;

	// Token: 0x04000C96 RID: 3222
	private Vector3 spectateFramingPos;

	// Token: 0x04000C97 RID: 3223
	private Quaternion spectateFramingRot;

	// Token: 0x04000C98 RID: 3224
	private Vector3 spectateBlendFromPos;

	// Token: 0x04000C99 RID: 3225
	private Quaternion spectateBlendFromRot;

	// Token: 0x04000C9A RID: 3226
	private float spectateBlend = 1f;

	// Token: 0x04000C9B RID: 3227
	private bool _skipMouseDeltaOneFrame;
}
