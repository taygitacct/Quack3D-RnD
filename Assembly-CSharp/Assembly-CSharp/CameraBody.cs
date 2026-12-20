using System;
using CinemaProCams;
using UnityEngine;

// Token: 0x02000022 RID: 34
[ExecuteInEditMode]
public class CameraBody : MonoBehaviour
{
	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060000D5 RID: 213 RVA: 0x00008B10 File Offset: 0x00006D10
	// (set) Token: 0x060000D6 RID: 214 RVA: 0x00008B17 File Offset: 0x00006D17
	public static RenderTexture CameraPreview
	{
		get
		{
			return CameraBody._cameraPreview;
		}
		set
		{
			CameraBody._cameraPreview = value;
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x060000D7 RID: 215 RVA: 0x00008B1F File Offset: 0x00006D1F
	// (set) Token: 0x060000D8 RID: 216 RVA: 0x00008B27 File Offset: 0x00006D27
	public UnitOfMeasure UnitOfMeasure
	{
		get
		{
			return this._unitOfMeasure;
		}
		set
		{
			this._unitOfMeasure = value;
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x060000D9 RID: 217 RVA: 0x00008B30 File Offset: 0x00006D30
	// (set) Token: 0x060000DA RID: 218 RVA: 0x00008B38 File Offset: 0x00006D38
	public string FilmFormatName
	{
		get
		{
			return this._filmFormatName;
		}
		set
		{
			this._filmFormatName = value;
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060000DB RID: 219 RVA: 0x00008B41 File Offset: 0x00006D41
	// (set) Token: 0x060000DC RID: 220 RVA: 0x00008B49 File Offset: 0x00006D49
	public string ScreenSizeName
	{
		get
		{
			return this._screenSizeName;
		}
		set
		{
			this._screenSizeName = value;
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x060000DD RID: 221 RVA: 0x00008B52 File Offset: 0x00006D52
	// (set) Token: 0x060000DE RID: 222 RVA: 0x00008B5A File Offset: 0x00006D5A
	public Camera NodalCamera
	{
		get
		{
			return this._nodalCamera;
		}
		set
		{
			this._nodalCamera = value;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x060000DF RID: 223 RVA: 0x00008B63 File Offset: 0x00006D63
	// (set) Token: 0x060000E0 RID: 224 RVA: 0x00008B6B File Offset: 0x00006D6B
	public CSDOFScatter[] DepthOfField
	{
		get
		{
			return this._dofComponents;
		}
		set
		{
			this._dofComponents = value;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x060000E1 RID: 225 RVA: 0x00008B74 File Offset: 0x00006D74
	// (set) Token: 0x060000E2 RID: 226 RVA: 0x00008B7C File Offset: 0x00006D7C
	public Transform FocusTransform
	{
		get
		{
			return this._focusTransform;
		}
		set
		{
			this._focusTransform = value;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x060000E3 RID: 227 RVA: 0x00008B85 File Offset: 0x00006D85
	// (set) Token: 0x060000E4 RID: 228 RVA: 0x00008B8D File Offset: 0x00006D8D
	public Transform RigTransform
	{
		get
		{
			return this._rigTransform;
		}
		set
		{
			this._rigTransform = value;
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060000E5 RID: 229 RVA: 0x00008B96 File Offset: 0x00006D96
	// (set) Token: 0x060000E6 RID: 230 RVA: 0x00008B9E File Offset: 0x00006D9E
	public Vector3 FilmPlaneOffset
	{
		get
		{
			return this._fpOffset;
		}
		set
		{
			this._fpOffset = value;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x060000E7 RID: 231 RVA: 0x00008BA7 File Offset: 0x00006DA7
	// (set) Token: 0x060000E8 RID: 232 RVA: 0x00008BAF File Offset: 0x00006DAF
	public ProCamsLensDataTable.FOVData[] LensFOVList
	{
		get
		{
			return this._lensFOVList;
		}
		set
		{
			this._lensFOVList = value;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x060000E9 RID: 233 RVA: 0x00008BB8 File Offset: 0x00006DB8
	// (set) Token: 0x060000EA RID: 234 RVA: 0x00008BC0 File Offset: 0x00006DC0
	public int IndexOfFStop
	{
		get
		{
			return this._fstopIndex;
		}
		set
		{
			this._fstopIndex = value;
		}
	}

	// Token: 0x17000018 RID: 24
	// (get) Token: 0x060000EB RID: 235 RVA: 0x00008BC9 File Offset: 0x00006DC9
	// (set) Token: 0x060000EC RID: 236 RVA: 0x00008BD1 File Offset: 0x00006DD1
	public int IndexOfLens
	{
		get
		{
			return this._lensIndex;
		}
		set
		{
			this._lensIndex = value;
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x060000ED RID: 237 RVA: 0x00008BDA File Offset: 0x00006DDA
	// (set) Token: 0x060000EE RID: 238 RVA: 0x00008BE2 File Offset: 0x00006DE2
	public int IndexOfLensKit
	{
		get
		{
			return this._lensKitIndex;
		}
		set
		{
			this._lensKitIndex = value;
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x060000EF RID: 239 RVA: 0x00008BEB File Offset: 0x00006DEB
	// (set) Token: 0x060000F0 RID: 240 RVA: 0x00008BF3 File Offset: 0x00006DF3
	public string CameraSpecs
	{
		get
		{
			return this._cameraSpecs;
		}
		set
		{
			this._cameraSpecs = value;
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x060000F1 RID: 241 RVA: 0x00008BFC File Offset: 0x00006DFC
	// (set) Token: 0x060000F2 RID: 242 RVA: 0x00008C04 File Offset: 0x00006E04
	public string CameraDescription
	{
		get
		{
			return this._cameraDesc;
		}
		set
		{
			this._cameraDesc = value;
		}
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x060000F3 RID: 243 RVA: 0x00008C0D File Offset: 0x00006E0D
	// (set) Token: 0x060000F4 RID: 244 RVA: 0x00008C15 File Offset: 0x00006E15
	public string LensKitName
	{
		get
		{
			return this._lensKitName;
		}
		set
		{
			this._lensKitName = value;
		}
	}

	// Token: 0x1700001D RID: 29
	// (get) Token: 0x060000F5 RID: 245 RVA: 0x00008C1E File Offset: 0x00006E1E
	// (set) Token: 0x060000F6 RID: 246 RVA: 0x00008C26 File Offset: 0x00006E26
	public float DOFFarLimit
	{
		get
		{
			return this._dofFarLimit;
		}
		set
		{
			this._dofFarLimit = value;
		}
	}

	// Token: 0x1700001E RID: 30
	// (get) Token: 0x060000F7 RID: 247 RVA: 0x00008C2F File Offset: 0x00006E2F
	// (set) Token: 0x060000F8 RID: 248 RVA: 0x00008C37 File Offset: 0x00006E37
	public float DOFNearLimit
	{
		get
		{
			return this._dofNearLimit;
		}
		set
		{
			this._dofNearLimit = value;
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x060000F9 RID: 249 RVA: 0x00008C40 File Offset: 0x00006E40
	// (set) Token: 0x060000FA RID: 250 RVA: 0x00008C48 File Offset: 0x00006E48
	public float DOFTotal
	{
		get
		{
			return this._dofDistTotal;
		}
		set
		{
			this._dofDistTotal = value;
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x060000FB RID: 251 RVA: 0x00008C51 File Offset: 0x00006E51
	// (set) Token: 0x060000FC RID: 252 RVA: 0x00008C59 File Offset: 0x00006E59
	public float FocusDistance
	{
		get
		{
			return this._focusDist;
		}
		set
		{
			this._focusDist = value;
		}
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x060000FD RID: 253 RVA: 0x00008C62 File Offset: 0x00006E62
	// (set) Token: 0x060000FE RID: 254 RVA: 0x00008C6A File Offset: 0x00006E6A
	public bool CenterOnSubject
	{
		get
		{
			return this._centerOnSubject;
		}
		set
		{
			this._centerOnSubject = value;
		}
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x060000FF RID: 255 RVA: 0x00008C73 File Offset: 0x00006E73
	// (set) Token: 0x06000100 RID: 256 RVA: 0x00008C7B File Offset: 0x00006E7B
	public bool ClickToFocus
	{
		get
		{
			return this._clickToFocus;
		}
		set
		{
			this._clickToFocus = value;
		}
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000101 RID: 257 RVA: 0x00008C84 File Offset: 0x00006E84
	// (set) Token: 0x06000102 RID: 258 RVA: 0x00008C8C File Offset: 0x00006E8C
	public bool ShowGizmos
	{
		get
		{
			return this._showGizmos;
		}
		set
		{
			this._showGizmos = value;
		}
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00008C95 File Offset: 0x00006E95
	private void Awake()
	{
		this._nodalCamera = base.GetComponent<Camera>();
		this._dofComponents = base.GetComponents<CSDOFScatter>();
		if (this._nodalCamera == null)
		{
			this.CreateNodalCamera();
			this._nodalCamera = base.GetComponentInChildren<Camera>();
		}
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00008CD0 File Offset: 0x00006ED0
	private void Start()
	{
		ProCamsLensDataTable.FilmFormatData filmFormat = ProCamsLensDataTable.Instance.GetFilmFormat(this._filmFormatName);
		if (filmFormat != null)
		{
			ProCamsLensDataTable.LensKitData lensKitData = filmFormat.GetLensKitData(this._lensKitIndex);
			if (lensKitData != null)
			{
				this._lensFOVList = lensKitData._fovDataset.ToArray();
			}
		}
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00008D12 File Offset: 0x00006F12
	private void Update()
	{
		this.CallUpdate();
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00008D1C File Offset: 0x00006F1C
	private void OnDrawGizmos()
	{
		if (this._showGizmos && this._lensFOVList != null)
		{
			float num = this._dofNearLimit * 0.3048f;
			float num2 = this._dofFarLimit * 0.3048f;
			float num3 = this._focusDist;
			if (this._unitOfMeasure == UnitOfMeasure.Imperial)
			{
				num = this._dofNearLimit * 0.3048f;
				num2 = this._dofFarLimit * 0.3048f;
				num3 = this._focusDist * 0.3048f;
			}
			Transform transform = this._nodalCamera.transform;
			Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
			Vector3 a = Vector3.forward * num;
			Vector3 a2 = Vector3.forward * num2;
			Vector3 vector = Vector3.forward * num3;
			Vector3 a3 = Vector3.forward * this._nodalCamera.nearClipPlane;
			Vector3 a4 = Vector3.forward * this._nodalCamera.farClipPlane;
			float num4 = 0f;
			ProCamsLensDataTable.FilmFormatData filmFormat = ProCamsLensDataTable.Instance.GetFilmFormat(this._filmFormatName);
			if (filmFormat != null)
			{
				num4 = Lens.GetHorizontalFOV(filmFormat._aspect, this._lensFOVList[this._lensIndex]._unityVFOV);
			}
			float num5 = Mathf.Tan(0.017453292f * (num4 / 2f));
			float d = num5 * num;
			float d2 = num5 * num2;
			float d3 = num5 * num3;
			float d4 = num5 * this._nodalCamera.nearClipPlane;
			float d5 = num5 * this._nodalCamera.farClipPlane;
			Vector3 b = Vector3.right * d;
			Vector3 b2 = Vector3.right * d2;
			Vector3 b3 = Vector3.right * d3;
			Vector3 b4 = Vector3.right * d4;
			Vector3 b5 = Vector3.right * d5;
			num4 = this._lensFOVList[this._lensIndex]._unityVFOV;
			float num6 = Mathf.Tan(0.017453292f * (num4 / 2f));
			d = num6 * num;
			d2 = num6 * num2;
			d3 = num6 * num3;
			d4 = num6 * this._nodalCamera.nearClipPlane;
			d5 = num6 * this._nodalCamera.farClipPlane;
			Vector3 b6 = Vector3.up * d;
			Vector3 b7 = Vector3.up * d2;
			Vector3 b8 = Vector3.up * d3;
			Vector3 b9 = Vector3.up * d4;
			Vector3 b10 = Vector3.up * d5;
			Vector3 from = a - b - b6;
			Vector3 vector2 = a - b + b6;
			Vector3 vector3 = a + b - b6;
			Vector3 vector4 = a + b + b6;
			Vector3 from2 = vector - b3 - b8;
			Vector3 vector5 = vector - b3 + b8;
			Vector3 vector6 = vector + b3 - b8;
			Vector3 to = vector + b3 + b8;
			Vector3 vector7 = a2 - b2 - b7;
			Vector3 vector8 = a2 - b2 + b7;
			Vector3 vector9 = a2 + b2 - b7;
			Vector3 to2 = a2 + b2 + b7;
			Vector3 from3 = a3 - b4 - b9;
			Vector3 from4 = a3 - b4 + b9;
			Vector3 from5 = a3 + b4 - b9;
			Vector3 from6 = a3 + b4 + b9;
			Vector3 vector10 = a4 - b5 - b10;
			Vector3 vector11 = a4 - b5 + b10;
			Vector3 vector12 = a4 + b5 - b10;
			Vector3 to3 = a4 + b5 + b10;
			Gizmos.color = Color.white;
			Gizmos.DrawLine(vector10, vector12);
			Gizmos.DrawLine(vector11, to3);
			Gizmos.DrawLine(vector10, vector11);
			Gizmos.DrawLine(vector12, to3);
			Gizmos.DrawLine(from3, vector10);
			Gizmos.DrawLine(from5, vector12);
			Gizmos.DrawLine(from4, vector11);
			Gizmos.DrawLine(from6, to3);
			Gizmos.color = Color.cyan;
			Gizmos.DrawLine(from, vector3);
			Gizmos.DrawLine(from, vector2);
			Gizmos.DrawLine(vector2, vector4);
			Gizmos.DrawLine(vector3, vector4);
			if (this._dofFarLimit >= 0f)
			{
				Gizmos.DrawLine(vector7, vector9);
				Gizmos.DrawLine(vector8, to2);
				Gizmos.DrawLine(vector7, vector8);
				Gizmos.DrawLine(vector9, to2);
				Gizmos.DrawLine(from, vector7);
				Gizmos.DrawLine(vector3, vector9);
				Gizmos.DrawLine(vector2, vector8);
				Gizmos.DrawLine(vector4, to2);
			}
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(from2, vector5);
			Gizmos.DrawLine(from2, vector6);
			Gizmos.DrawLine(vector6, to);
			Gizmos.DrawLine(vector5, to);
			Gizmos.DrawLine(Vector3.zero, vector);
			if (this.ShowBody)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawWireCube(Vector3.zero, new Vector3(0.01f, 0.01f, 0.02f));
				Gizmos.DrawWireCube(Vector3.forward * -0.1f, new Vector3(0.05f, 0.08f, 0.175f));
			}
		}
	}

	// Token: 0x06000107 RID: 263 RVA: 0x00009228 File Offset: 0x00007428
	public void CallUpdate()
	{
		if (this._focusDist < 0f)
		{
			this._focusDist = 0f;
		}
		if (this._fstopIndex < 0 || this._fstopIndex >= FStop.list.Length)
		{
			this._fstopIndex = 0;
		}
		if (this._lensFOVList == null)
		{
			ProCamsLensDataTable.FilmFormatData filmFormat = ProCamsLensDataTable.Instance.GetFilmFormat(this._filmFormatName);
			if (filmFormat != null)
			{
				ProCamsLensDataTable.LensKitData lensKitData = filmFormat.GetLensKitData(this._lensKitIndex);
				if (lensKitData != null)
				{
					this._lensFOVList = lensKitData._fovDataset.ToArray();
				}
			}
		}
		if (this._lensIndex < 0 || this._lensIndex >= this._lensFOVList.Length)
		{
			this._lensIndex = 0;
		}
		this.UpdateTransforms();
		this.NodalCamera.fieldOfView = this._lensFOVList[this._lensIndex]._unityVFOV;
		this.UpdateDepthOfField();
	}

	// Token: 0x06000108 RID: 264 RVA: 0x000092F2 File Offset: 0x000074F2
	private void UpdateTransforms()
	{
		if (this._rigTransform != null)
		{
			base.transform.position = this._rigTransform.position;
			base.transform.rotation = this._rigTransform.rotation;
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00009330 File Offset: 0x00007530
	private void UpdateDepthOfField()
	{
		this.CalculateDepthOfField();
		this._dofComponents = this._nodalCamera.GetComponentsInChildren<CSDOFScatter>();
		foreach (CSDOFScatter csdofscatter in this._dofComponents)
		{
			csdofscatter.aperture = (float)this._lensFOVList[this._lensIndex]._focalLength / FStop.list[this._fstopIndex].fstop;
			if (this._unitOfMeasure == UnitOfMeasure.Imperial)
			{
				csdofscatter.focalLength = ProCamsUtility.Convert(this._focusDist, Units.Foot, Units.Meter);
			}
			else
			{
				csdofscatter.focalLength = this._focusDist;
			}
		}
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000093C2 File Offset: 0x000075C2
	private void CreateNodalCamera()
	{
		base.gameObject.AddComponent<Camera>();
		base.gameObject.AddComponent<CSDOFScatter>();
	}

	// Token: 0x0600010B RID: 267 RVA: 0x000093DC File Offset: 0x000075DC
	private void CalculateDepthOfField()
	{
		float num = ProCamsUtility.Convert((float)this._lensFOVList[this._lensIndex]._focalLength, Units.Millimeter, Units.Inch);
		float fstop = FStop.list[this._fstopIndex].fstop;
		float num2;
		if (this._unitOfMeasure == UnitOfMeasure.Imperial)
		{
			num2 = ProCamsUtility.Convert(this._focusDist, Units.Foot, Units.Inch);
		}
		else
		{
			num2 = ProCamsUtility.Convert(this._focusDist, Units.Meter, Units.Inch);
		}
		float num3 = num * num / (fstop * 0.001f);
		float num4 = num3 * num2 / (num3 + (num2 - num));
		float num5 = num3 * num2 / (num3 - (num2 - num));
		float num6 = num5 - num4;
		num6 = ProCamsUtility.Convert(num6, Units.Inch, Units.Foot);
		num6 = ProCamsUtility.Truncate(num6, 2);
		num4 = ProCamsUtility.Convert(num4, Units.Inch, Units.Foot);
		num4 = ProCamsUtility.Truncate(num4, 2);
		num5 = ProCamsUtility.Convert(num5, Units.Inch, Units.Foot);
		num5 = ProCamsUtility.Truncate(num5, 2);
		this._dofDistTotal = num6;
		this._dofNearLimit = num4;
		this._dofFarLimit = num5;
		num2 = ProCamsUtility.Convert(num2, Units.Inch, Units.Meter);
	}

	// Token: 0x040000DC RID: 220
	private static RenderTexture _cameraPreview;

	// Token: 0x040000DD RID: 221
	[SerializeField]
	private UnitOfMeasure _unitOfMeasure;

	// Token: 0x040000DE RID: 222
	[SerializeField]
	private string _filmFormatName;

	// Token: 0x040000DF RID: 223
	[SerializeField]
	private string _screenSizeName;

	// Token: 0x040000E0 RID: 224
	[SerializeField]
	private Camera _nodalCamera;

	// Token: 0x040000E1 RID: 225
	[SerializeField]
	private CSDOFScatter[] _dofComponents;

	// Token: 0x040000E2 RID: 226
	[SerializeField]
	private Transform _focusTransform;

	// Token: 0x040000E3 RID: 227
	[SerializeField]
	private Transform _rigTransform;

	// Token: 0x040000E4 RID: 228
	[SerializeField]
	private Vector3 _fpOffset;

	// Token: 0x040000E5 RID: 229
	[SerializeField]
	private ProCamsLensDataTable.FOVData[] _lensFOVList;

	// Token: 0x040000E6 RID: 230
	[SerializeField]
	private int _fstopIndex;

	// Token: 0x040000E7 RID: 231
	[SerializeField]
	private int _lensIndex;

	// Token: 0x040000E8 RID: 232
	[SerializeField]
	private int _lensKitIndex;

	// Token: 0x040000E9 RID: 233
	[SerializeField]
	private string _cameraSpecs;

	// Token: 0x040000EA RID: 234
	[SerializeField]
	private string _cameraDesc;

	// Token: 0x040000EB RID: 235
	[SerializeField]
	private string _lensKitName;

	// Token: 0x040000EC RID: 236
	[SerializeField]
	private float _dofFarLimit;

	// Token: 0x040000ED RID: 237
	[SerializeField]
	private float _dofNearLimit;

	// Token: 0x040000EE RID: 238
	[SerializeField]
	private float _dofDistTotal;

	// Token: 0x040000EF RID: 239
	[SerializeField]
	private float _focusDist;

	// Token: 0x040000F0 RID: 240
	[SerializeField]
	private bool _centerOnSubject;

	// Token: 0x040000F1 RID: 241
	[SerializeField]
	private bool _clickToFocus;

	// Token: 0x040000F2 RID: 242
	[SerializeField]
	private bool _showGizmos = true;

	// Token: 0x040000F3 RID: 243
	public bool ShowBody;
}
