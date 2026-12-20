using System;
using CinemaProCams;
using UnityEngine;

// Token: 0x0200002E RID: 46
[RequireComponent(typeof(CameraBody))]
[ExecuteInEditMode]
public class Stereo3D : MonoBehaviour
{
	// Token: 0x17000028 RID: 40
	// (get) Token: 0x0600012F RID: 303 RVA: 0x0000A4A6 File Offset: 0x000086A6
	public CameraBody CB
	{
		get
		{
			return this._cameraBody;
		}
	}

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x06000130 RID: 304 RVA: 0x0000A4AE File Offset: 0x000086AE
	// (set) Token: 0x06000131 RID: 305 RVA: 0x0000A4B6 File Offset: 0x000086B6
	public int SelectedRig
	{
		get
		{
			return this._selectedRig;
		}
		set
		{
			this._selectedRig = value;
		}
	}

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x06000132 RID: 306 RVA: 0x0000A4BF File Offset: 0x000086BF
	public Material StereoMaterial
	{
		get
		{
			return this._stereoMaterial;
		}
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000133 RID: 307 RVA: 0x0000A4C7 File Offset: 0x000086C7
	public float MinInteraxial
	{
		get
		{
			return this._minInteraxial;
		}
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000134 RID: 308 RVA: 0x0000A4CF File Offset: 0x000086CF
	public float MaxInteraxial
	{
		get
		{
			return this._maxInteraxial;
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000135 RID: 309 RVA: 0x0000A4D7 File Offset: 0x000086D7
	// (set) Token: 0x06000136 RID: 310 RVA: 0x0000A4DF File Offset: 0x000086DF
	public float Interaxial
	{
		get
		{
			return this._interaxial;
		}
		set
		{
			this._interaxial = value;
		}
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000137 RID: 311 RVA: 0x0000A4E8 File Offset: 0x000086E8
	public float MinConvergence
	{
		get
		{
			return this._minConvergence;
		}
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x06000138 RID: 312 RVA: 0x0000A4F0 File Offset: 0x000086F0
	public float MaxConvergence
	{
		get
		{
			return this._maxConvergence;
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x06000139 RID: 313 RVA: 0x0000A4F8 File Offset: 0x000086F8
	// (set) Token: 0x0600013A RID: 314 RVA: 0x0000A500 File Offset: 0x00008700
	public float Convergence
	{
		get
		{
			return this._convergence;
		}
		set
		{
			this._convergence = value;
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x0600013B RID: 315 RVA: 0x0000A509 File Offset: 0x00008709
	// (set) Token: 0x0600013C RID: 316 RVA: 0x0000A511 File Offset: 0x00008711
	public StereoState State
	{
		get
		{
			return this._sstate;
		}
		set
		{
			this._sstate = value;
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x0600013D RID: 317 RVA: 0x0000A51A File Offset: 0x0000871A
	// (set) Token: 0x0600013E RID: 318 RVA: 0x0000A522 File Offset: 0x00008722
	public int TargetFrameRate { get; set; }

	// Token: 0x0600013F RID: 319 RVA: 0x0000A52C File Offset: 0x0000872C
	private void Awake()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		this._cameraBody = base.GetComponent<CameraBody>();
		foreach (object obj in this._cameraBody.NodalCamera.transform)
		{
			Transform transform = (Transform)obj;
			if (!flag && (flag = (transform.name == "left_cam")))
			{
				this._leftCam = transform.gameObject;
			}
			if (!flag2 && (flag2 = (transform.name == "right_cam")))
			{
				this._rightCam = transform.gameObject;
			}
			if (!flag3 && (flag3 = (transform.name == "track")))
			{
				this._trackObject = transform.gameObject;
			}
		}
		if (!flag)
		{
			this._leftCam = new GameObject("left_cam", new Type[]
			{
				typeof(Camera),
				typeof(CSDOFScatter)
			});
		}
		if (!flag2)
		{
			this._rightCam = new GameObject("right_cam", new Type[]
			{
				typeof(Camera),
				typeof(CSDOFScatter)
			});
		}
		if (!flag3)
		{
			this._trackObject = new GameObject("track");
		}
		this._leftCam.transform.parent = this._cameraBody.NodalCamera.transform;
		this._rightCam.transform.parent = this._cameraBody.NodalCamera.transform;
		this._trackObject.transform.parent = this._cameraBody.NodalCamera.transform;
		this._leftCam.transform.position = Vector3.zero;
		this._rightCam.transform.position = Vector3.zero;
		if (this._leftCamRT != null)
		{
			this._leftCamRT.Release();
		}
		if (this._rightCamRT != null)
		{
			this._rightCamRT.Release();
		}
		this._leftCamRT = new RenderTexture(Screen.width, Screen.height, 24);
		this._rightCamRT = new RenderTexture(Screen.width, Screen.height, 24);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x0000A774 File Offset: 0x00008974
	private void Start()
	{
		this.SetMode(this._sstate);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000A782 File Offset: 0x00008982
	private void OnApplicationQuit()
	{
		this._leftCamRT.Release();
		this._rightCamRT.Release();
	}

	// Token: 0x06000142 RID: 322 RVA: 0x0000A79C File Offset: 0x0000899C
	public void SetDefault()
	{
		Camera nodalCamera = this._cameraBody.NodalCamera;
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.renderingPath = nodalCamera.renderingPath;
		component2.renderingPath = nodalCamera.renderingPath;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0000A7E4 File Offset: 0x000089E4
	public void SetTargetTextures(RenderTexture l, RenderTexture r)
	{
		if (this._leftCamRT.width != Screen.width || this._leftCamRT.height != Screen.height)
		{
			this._leftCamRT.Release();
			this._leftCamRT = new RenderTexture(Screen.width, Screen.height, 24);
		}
		if (this._rightCamRT.width != Screen.width || this._rightCamRT.height != Screen.height)
		{
			this._rightCamRT.Release();
			this._rightCamRT = new RenderTexture(Screen.width, Screen.height, 24);
		}
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.targetTexture = this._leftCamRT;
		component2.targetTexture = this._rightCamRT;
		this._stereoMaterial.SetTexture("_LeftTex", this._rightCamRT);
		this._stereoMaterial.SetTexture("_RightTex", this._leftCamRT);
	}

	// Token: 0x06000144 RID: 324 RVA: 0x0000A8D8 File Offset: 0x00008AD8
	public void SetParentCamera()
	{
		this._leftCam.transform.parent = this._cameraBody.NodalCamera.transform;
		this._rightCam.transform.parent = this._cameraBody.NodalCamera.transform;
		this._trackObject.transform.parent = this._cameraBody.NodalCamera.transform;
		this._leftCam.transform.position = Vector3.zero;
		this._rightCam.transform.position = Vector3.zero;
		Camera nodalCamera = this._cameraBody.NodalCamera;
		nodalCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
		nodalCamera.clearFlags = CameraClearFlags.Nothing;
	}

	// Token: 0x06000145 RID: 325 RVA: 0x0000A9A0 File Offset: 0x00008BA0
	private void SetInterlace()
	{
		this.SetDefault();
		this.SetTargetTextures(this._leftCamRT, this._rightCamRT);
		Camera nodalCamera = this._cameraBody.NodalCamera;
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.depth = nodalCamera.depth - 2f;
		component2.depth = nodalCamera.depth - 1f;
		component.enabled = true;
		component2.enabled = true;
		component.rect = new Rect(0f, 0f, 1f, 1f);
		component2.rect = new Rect(0f, 0f, 1f, 1f);
		this.UpdateView();
		this.SetParentCamera();
	}

	// Token: 0x06000146 RID: 326 RVA: 0x0000AA64 File Offset: 0x00008C64
	private void SetReversedInterlace()
	{
		this.SetDefault();
		this.SetTargetTextures(this._rightCamRT, this._leftCamRT);
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.targetTexture = this._leftCamRT;
		component2.targetTexture = this._rightCamRT;
		this._stereoMaterial.SetTexture("_LeftTex", this._leftCamRT);
		this._stereoMaterial.SetTexture("_RightTex", this._rightCamRT);
		Camera nodalCamera = this._cameraBody.NodalCamera;
		component.depth = nodalCamera.depth - 2f;
		component2.depth = nodalCamera.depth - 1f;
		component.enabled = true;
		component2.enabled = true;
		component.rect = new Rect(0f, 0f, 1f, 1f);
		component2.rect = new Rect(0f, 0f, 1f, 1f);
		this.UpdateView();
		this.SetParentCamera();
	}

	// Token: 0x06000147 RID: 327 RVA: 0x0000AB6C File Offset: 0x00008D6C
	private void SetAnaglyph()
	{
		this.SetDefault();
		this.SetTargetTextures(this._leftCamRT, this._rightCamRT);
		this._stereoMaterial.SetVector("_Balance_Left_R", new Vector4(1f, 0f, 0f, 0f));
		this._stereoMaterial.SetVector("_Balance_Right_G", new Vector4(0f, 1f, 0f, 0f));
		this._stereoMaterial.SetVector("_Balance_Right_B", new Vector4(0f, 0f, 1f, 0f));
		Camera nodalCamera = this._cameraBody.NodalCamera;
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.depth = nodalCamera.depth - 2f;
		component2.depth = nodalCamera.depth - 1f;
		component.enabled = true;
		component2.enabled = true;
		component.rect = new Rect(0f, 0f, 1f, 1f);
		component2.rect = new Rect(0f, 0f, 1f, 1f);
		this.UpdateView();
		this.SetParentCamera();
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0000ACAC File Offset: 0x00008EAC
	private void SetShutter()
	{
		this.SetDefault();
		Camera nodalCamera = this._cameraBody.NodalCamera;
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.targetTexture = null;
		component2.targetTexture = null;
		component.depth = nodalCamera.depth + 1f;
		component2.depth = nodalCamera.depth + 1f;
		component.enabled = true;
		component2.enabled = false;
		component.rect = new Rect(0f, 0f, 1f, 1f);
		component2.rect = new Rect(0f, 0f, 1f, 1f);
		this.UpdateView();
		this.SetParentCamera();
		QualitySettings.vSyncCount = 1;
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0000AD74 File Offset: 0x00008F74
	private void SetSideBySide(bool isReversed)
	{
		this.SetDefault();
		Camera nodalCamera = this._cameraBody.NodalCamera;
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.targetTexture = null;
		component2.targetTexture = null;
		component.depth = nodalCamera.depth + 1f;
		component2.depth = nodalCamera.depth + 1f;
		component.enabled = true;
		component2.enabled = false;
		if (!isReversed)
		{
			component.rect = new Rect(0f, 0f, 0.5f, 1f);
			component2.rect = new Rect(0.5f, 0f, 0.5f, 1f);
		}
		else
		{
			component.rect = new Rect(0.5f, 0f, 0.5f, 1f);
			component2.rect = new Rect(0f, 0f, 0.5f, 1f);
		}
		this.UpdateView();
		this.SetParentCamera();
	}

	// Token: 0x0600014A RID: 330 RVA: 0x0000AE78 File Offset: 0x00009078
	private void SetTopBottom(bool isReversed)
	{
		this.SetDefault();
		Camera nodalCamera = this._cameraBody.NodalCamera;
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		component.targetTexture = null;
		component2.targetTexture = null;
		component.depth = nodalCamera.depth + 1f;
		component2.depth = nodalCamera.depth + 1f;
		component.enabled = true;
		component2.enabled = false;
		if (isReversed)
		{
			component.rect = new Rect(0f, 0f, 1f, 0.5f);
			component2.rect = new Rect(0f, 0.5f, 1f, 0.5f);
		}
		else
		{
			component.rect = new Rect(0f, 0.5f, 1f, 0.5f);
			component2.rect = new Rect(0f, 0f, 1f, 0.5f);
		}
		this.UpdateView();
		this.SetParentCamera();
	}

	// Token: 0x0600014B RID: 331 RVA: 0x0000AF7C File Offset: 0x0000917C
	private void OnDrawGizmos()
	{
		if (this.ShowBody)
		{
			Gizmos.color = Color.red;
			Gizmos.matrix = Matrix4x4.TRS(this._leftCam.transform.position, this._leftCam.transform.rotation, this._leftCam.transform.lossyScale);
			Gizmos.DrawLine(Vector3.zero, Vector3.forward * 60f);
			Gizmos.DrawWireSphere(Vector3.zero, 0.01f);
			Gizmos.DrawWireCube(Vector3.back * 0.06f, new Vector3(0.03f, 0.04f, 0.1f));
			Gizmos.matrix = Matrix4x4.TRS(this._rightCam.transform.position, this._rightCam.transform.rotation, this._rightCam.transform.lossyScale);
			Gizmos.DrawLine(Vector3.zero, Vector3.forward * 60f);
			Gizmos.DrawWireSphere(Vector3.zero, 0.01f);
			Gizmos.DrawWireCube(Vector3.back * 0.06f, new Vector3(0.03f, 0.04f, 0.1f));
			Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, base.transform.lossyScale);
			Gizmos.DrawWireCube(Vector3.zero, new Vector3(0.2f, 0.1f, 0.2f));
		}
	}

	// Token: 0x0600014C RID: 332 RVA: 0x0000B0FB File Offset: 0x000092FB
	private void Update()
	{
		this.SetMode(this._sstate);
		this.CallUpdate();
	}

	// Token: 0x0600014D RID: 333 RVA: 0x0000B110 File Offset: 0x00009310
	private void CallUpdate()
	{
		this.SelectRig();
		this.Controls();
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		switch (this._sstate)
		{
		case StereoState.Interlace:
			this.CameraUpdate();
			return;
		case StereoState.ReversedInterlace:
			this.CameraUpdate();
			return;
		case StereoState.SideBySide:
			component2.enabled = true;
			component.enabled = true;
			return;
		case StereoState.ReversedSideBySide:
			component2.enabled = true;
			component.enabled = true;
			return;
		case StereoState.TopBottom:
			component2.enabled = true;
			component.enabled = true;
			return;
		case StereoState.ReversedTopBottom:
			component2.enabled = true;
			component.enabled = true;
			return;
		case StereoState.Anaglyph:
			this.CameraUpdate();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600014E RID: 334 RVA: 0x0000B1BC File Offset: 0x000093BC
	private void SelectRig()
	{
		switch (this._selectedRig)
		{
		case 0:
			this._minInteraxial = 0f;
			this._maxInteraxial = 0.07f;
			this._minConvergence = -5f;
			this._maxConvergence = 3f;
			return;
		case 1:
			this._minInteraxial = 0f;
			this._maxInteraxial = 0.1f;
			this._minConvergence = -1f;
			this._maxConvergence = 3f;
			return;
		case 2:
			this._minInteraxial = 0f;
			this._maxInteraxial = 0.2f;
			this._minConvergence = 0f;
			this._maxConvergence = 3f;
			return;
		default:
			return;
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x0000B26C File Offset: 0x0000946C
	private void Controls()
	{
		if (this._interaxial < this._maxInteraxial && Input.GetKey(KeyCode.E))
		{
			this._interaxial += Time.deltaTime * 0.1f;
			if (this._interaxial > this._maxInteraxial)
			{
				this._interaxial = this._maxInteraxial;
			}
		}
		if (this._interaxial > this._minInteraxial && Input.GetKey(KeyCode.Q))
		{
			this._interaxial -= Time.deltaTime * 0.1f;
			if (this._interaxial < this._minInteraxial)
			{
				this._interaxial = this._minInteraxial;
			}
		}
		if (this._convergence < this._maxConvergence && Input.GetKey(KeyCode.LeftShift))
		{
			this._convergence += Time.deltaTime * 2f;
			if (this._convergence > this._maxConvergence)
			{
				this._convergence = this._maxConvergence;
			}
		}
		if (this._convergence > this._minConvergence && Input.GetKey(KeyCode.LeftControl))
		{
			this._convergence -= Time.deltaTime * 2f;
			if (this._convergence < this._minConvergence)
			{
				this._convergence = this._minConvergence;
			}
		}
		if (Input.GetKey(KeyCode.N))
		{
			this._cameraBody.FocusDistance += 10f * Time.deltaTime;
		}
		if (this._cameraBody.FocusDistance > 0f && Input.GetKey(KeyCode.B))
		{
			this._cameraBody.FocusDistance -= 10f * Time.deltaTime;
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x0000B404 File Offset: 0x00009604
	private void CameraUpdate()
	{
		this._leftCam.GetComponent<Camera>().fieldOfView = this._cameraBody.NodalCamera.fieldOfView;
		this._leftCam.GetComponent<Camera>().nearClipPlane = this._cameraBody.NodalCamera.nearClipPlane;
		this._leftCam.GetComponent<Camera>().farClipPlane = this._cameraBody.NodalCamera.farClipPlane;
		this._rightCam.GetComponent<Camera>().fieldOfView = this._cameraBody.NodalCamera.fieldOfView;
		this._rightCam.GetComponent<Camera>().nearClipPlane = this._cameraBody.NodalCamera.nearClipPlane;
		this._rightCam.GetComponent<Camera>().farClipPlane = this._cameraBody.NodalCamera.farClipPlane;
	}

	// Token: 0x06000151 RID: 337 RVA: 0x0000B4D4 File Offset: 0x000096D4
	private void Converge()
	{
		Vector3 vector = new Vector3(0f, 0f, 10f);
		this._trackObject.transform.position = Vector3.SmoothDamp(this._trackObject.transform.position, base.transform.position + base.transform.forward * this._cameraBody.FocusDistance, ref vector, 0.15f);
	}

	// Token: 0x06000152 RID: 338 RVA: 0x0000B54E File Offset: 0x0000974E
	private void LateUpdate()
	{
		this.UpdateView();
	}

	// Token: 0x06000153 RID: 339 RVA: 0x0000B558 File Offset: 0x00009758
	private void UpdateView()
	{
		Camera component = this._leftCam.GetComponent<Camera>();
		Camera component2 = this._rightCam.GetComponent<Camera>();
		this._leftCam.transform.parent = this._cameraBody.NodalCamera.transform;
		this._rightCam.transform.parent = this._cameraBody.NodalCamera.transform;
		this._leftCam.transform.position = this._cameraBody.NodalCamera.transform.position + Vector3.Cross(this._cameraBody.NodalCamera.transform.forward, this._cameraBody.NodalCamera.transform.up) * (this._interaxial / 2f);
		this._rightCam.transform.position = this._cameraBody.NodalCamera.transform.position + -Vector3.Cross(this._cameraBody.NodalCamera.transform.forward, this._cameraBody.NodalCamera.transform.up) * (this._interaxial / 2f);
		component.projectionMatrix = this._cameraBody.NodalCamera.projectionMatrix;
		component2.projectionMatrix = this._cameraBody.NodalCamera.projectionMatrix;
		if (this._convergence > this._maxConvergence)
		{
			this._convergence = this._maxConvergence;
		}
		if (this._convergence < this._minConvergence)
		{
			this._convergence = this._minConvergence;
		}
		this._leftCam.transform.localRotation = Quaternion.identity;
		this._leftCam.transform.Rotate(this._leftCam.transform.up, this._convergence);
		this._rightCam.transform.localRotation = Quaternion.identity;
		this._rightCam.transform.Rotate(this._rightCam.transform.up, -this._convergence);
	}

	// Token: 0x06000154 RID: 340 RVA: 0x0000B76C File Offset: 0x0000996C
	public void SetMode(StereoState state)
	{
		if (!this._stereoMaterial)
		{
			this._stereoMaterial = (Material)Resources.Load("Stereo3D");
		}
		this._sstate = state;
		switch (state)
		{
		case StereoState.Interlace:
			this.SetInterlace();
			base.GetComponentInChildren<Stereo3DRenderer>().enabled = true;
			return;
		case StereoState.ReversedInterlace:
			this.SetReversedInterlace();
			base.GetComponentInChildren<Stereo3DRenderer>().enabled = true;
			return;
		case StereoState.SideBySide:
			this.SetSideBySide(false);
			base.GetComponentInChildren<Stereo3DRenderer>().enabled = false;
			return;
		case StereoState.ReversedSideBySide:
			this.SetSideBySide(true);
			base.GetComponentInChildren<Stereo3DRenderer>().enabled = false;
			return;
		case StereoState.TopBottom:
			this.SetTopBottom(false);
			base.GetComponentInChildren<Stereo3DRenderer>().enabled = false;
			return;
		case StereoState.ReversedTopBottom:
			this.SetTopBottom(true);
			base.GetComponentInChildren<Stereo3DRenderer>().enabled = false;
			return;
		case StereoState.Anaglyph:
			this.SetAnaglyph();
			base.GetComponentInChildren<Stereo3DRenderer>().enabled = true;
			return;
		default:
			return;
		}
	}

	// Token: 0x04000112 RID: 274
	private CameraBody _cameraBody;

	// Token: 0x04000113 RID: 275
	private RenderTexture _leftCamRT;

	// Token: 0x04000114 RID: 276
	private RenderTexture _rightCamRT;

	// Token: 0x04000115 RID: 277
	private GameObject _leftCam;

	// Token: 0x04000116 RID: 278
	private GameObject _rightCam;

	// Token: 0x04000117 RID: 279
	[SerializeField]
	private int _selectedRig;

	// Token: 0x04000118 RID: 280
	[SerializeField]
	private Material _stereoMaterial;

	// Token: 0x04000119 RID: 281
	[SerializeField]
	private float _minInteraxial;

	// Token: 0x0400011A RID: 282
	[SerializeField]
	private float _maxInteraxial;

	// Token: 0x0400011B RID: 283
	[SerializeField]
	private float _interaxial;

	// Token: 0x0400011C RID: 284
	[SerializeField]
	private float _minConvergence;

	// Token: 0x0400011D RID: 285
	[SerializeField]
	private float _maxConvergence;

	// Token: 0x0400011E RID: 286
	[SerializeField]
	private float _convergence;

	// Token: 0x0400011F RID: 287
	[SerializeField]
	private StereoState _sstate;

	// Token: 0x04000120 RID: 288
	[SerializeField]
	private int _targetFrameRate;

	// Token: 0x04000122 RID: 290
	private GameObject _trackObject;

	// Token: 0x04000123 RID: 291
	public bool ShowBody;
}
