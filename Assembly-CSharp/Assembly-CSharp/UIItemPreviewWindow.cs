using System;
using UnityEngine;

// Token: 0x02000693 RID: 1683
public class UIItemPreviewWindow : MonoBehaviour
{
	// Token: 0x06002E86 RID: 11910 RVA: 0x0012B4BC File Offset: 0x001296BC
	public static bool ContainsScreenPoint(Vector2 guiPoint)
	{
		return UIItemPreviewWindow.instance != null && (UIItemPreviewWindow.instance.drag != UIItemPreviewWindow.Drag.None || UIItemPreviewWindow.instance.windowRect.Contains(guiPoint) || UIItemPreviewWindow.instance.bgPicker.PopupContains(guiPoint));
	}

	// Token: 0x170004CB RID: 1227
	// (get) Token: 0x06002E87 RID: 11911 RVA: 0x0012B508 File Offset: 0x00129708
	public static bool IsOpen
	{
		get
		{
			return UIItemPreviewWindow.instance != null;
		}
	}

	// Token: 0x170004CC RID: 1228
	// (get) Token: 0x06002E88 RID: 11912 RVA: 0x0012B515 File Offset: 0x00129715
	public static object Owner
	{
		get
		{
			if (!(UIItemPreviewWindow.instance != null))
			{
				return null;
			}
			return UIItemPreviewWindow.instance.owner;
		}
	}

	// Token: 0x06002E89 RID: 11913 RVA: 0x0012B530 File Offset: 0x00129730
	public static void Show(EntityAsset asset, string title, Rect editorRect, Item bodyItem = null, bool keepView = false, object owner = null)
	{
		if (asset == null)
		{
			return;
		}
		if (UIItemPreviewWindow.instance == null)
		{
			GameObject gameObject = new GameObject("UIItemPreviewWindow");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			UIItemPreviewWindow.instance = gameObject.AddComponent<UIItemPreviewWindow>();
			UIItemPreviewWindow.instance.PlaceBeside(editorRect);
			keepView = false;
		}
		UIItemPreviewWindow.instance.owner = owner;
		UIItemPreviewWindow.instance.Open(asset, title, bodyItem, keepView);
	}

	// Token: 0x06002E8A RID: 11914 RVA: 0x0012B594 File Offset: 0x00129794
	public static void ShowStatus(string title, string message, Rect editorRect)
	{
		if (UIItemPreviewWindow.instance == null)
		{
			GameObject gameObject = new GameObject("UIItemPreviewWindow");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			UIItemPreviewWindow.instance = gameObject.AddComponent<UIItemPreviewWindow>();
			UIItemPreviewWindow.instance.PlaceBeside(editorRect);
		}
		UIItemPreviewWindow.instance.title = title;
		UIItemPreviewWindow.instance.status = message;
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x0012B5E9 File Offset: 0x001297E9
	public static void Close()
	{
		if (UIItemPreviewWindow.instance != null)
		{
			UnityEngine.Object.Destroy(UIItemPreviewWindow.instance.gameObject);
		}
	}

	// Token: 0x06002E8C RID: 11916 RVA: 0x0012B608 File Offset: 0x00129808
	private void Awake()
	{
		string text = "";
		try
		{
			text = PlayerPrefs.GetString("UIItemPreviewWindow.Bg", "1F1F24");
		}
		catch
		{
		}
		this.SetBg(IMGUIColorPicker.IsValidHex(text) ? text : "1F1F24");
	}

	// Token: 0x06002E8D RID: 11917 RVA: 0x0012B658 File Offset: 0x00129858
	private void SetBg(string hex)
	{
		this.bgHex = hex;
		this.bgHsv = IMGUIColorPicker.HexToHsv(hex);
		if (this.cam != null)
		{
			this.cam.backgroundColor = IMGUIColorPicker.HexToColor(hex);
		}
	}

	// Token: 0x06002E8E RID: 11918 RVA: 0x0012B68C File Offset: 0x0012988C
	private void PlaceBeside(Rect editor)
	{
		float width = this.windowRect.width;
		float num = (float)Screen.width - editor.xMax - 6f;
		float num2 = editor.x - 6f;
		float value = (num >= width || (num2 < width && num >= num2)) ? (editor.xMax + 6f) : (editor.x - 6f - width);
		this.windowRect.x = Mathf.Clamp(value, 0f, Mathf.Max(0f, (float)Screen.width - width));
		this.windowRect.y = Mathf.Clamp(editor.y, 0f, Mathf.Max(0f, (float)Screen.height - this.windowRect.height));
	}

	// Token: 0x06002E8F RID: 11919 RVA: 0x0012B760 File Offset: 0x00129960
	private void Open(EntityAsset asset, string newTitle, Item bodyItem, bool keepView)
	{
		this.EnsureRig();
		this.title = newTitle;
		this.status = "loading…";
		this.framed = false;
		this.settleFrames = 0;
		this.waitLeft = 10f;
		if (!keepView)
		{
			this.ResetView();
		}
		this.rigAnchor.localRotation = Quaternion.Euler(0f, 180f, 0f);
		this.gen.ShowModel(asset, bodyItem);
	}

	// Token: 0x06002E90 RID: 11920 RVA: 0x0012B7D4 File Offset: 0x001299D4
	private void ResetView()
	{
		this.yaw = 0f;
		this.pitch = 0f;
		this.zoom = 1f;
		this.pan = Vector2.zero;
	}

	// Token: 0x06002E91 RID: 11921 RVA: 0x0012B804 File Offset: 0x00129A04
	private void EnsureRig()
	{
		if (this.rigGO != null)
		{
			return;
		}
		this.rigGO = new GameObject("UIItemPreviewWindow_Rig");
		UnityEngine.Object.DontDestroyOnLoad(this.rigGO);
		this.rigGO.transform.position = UIItemPreviewWindow.RigPosition;
		this.rigAnchor = new GameObject("Anchor").transform;
		this.rigAnchor.SetParent(this.rigGO.transform, false);
		GameObject gameObject = new GameObject("PreviewCam");
		gameObject.transform.SetParent(this.rigGO.transform, false);
		this.cam = gameObject.AddComponent<Camera>();
		this.cam.cullingMask = 2097152;
		this.cam.clearFlags = CameraClearFlags.Color;
		this.cam.backgroundColor = IMGUIColorPicker.HexToColor(this.bgHex);
		this.cam.fieldOfView = 35f;
		this.cam.allowHDR = false;
		this.cam.enabled = false;
		this.MatchTextureToImage(true);
		this.gen = this.rigGO.AddComponent<NPCPreviewGenerator>();
		this.gen.GOPosition = this.rigAnchor;
		this.gen.TargetLayer = 21;
	}

	// Token: 0x06002E92 RID: 11922 RVA: 0x0012B93C File Offset: 0x00129B3C
	private void MatchTextureToImage(bool force)
	{
		float num = 1.5f;
		float num2 = Mathf.Max(new float[]
		{
			this.imageRect.width,
			this.imageRect.height,
			1f
		}) * num;
		float num3 = (num2 > 2048f) ? (2048f / num2) : 1f;
		int num4 = Mathf.Clamp(Mathf.CeilToInt(this.imageRect.width * num * num3), 64, 2048);
		int num5 = Mathf.Clamp(Mathf.CeilToInt(this.imageRect.height * num * num3), 64, 2048);
		if (this.rt != null && ((this.rt.width == num4 && this.rt.height == num5) || (!force && (float)Mathf.Abs(this.rt.width - num4) < (float)num4 * 0.25f && (float)Mathf.Abs(this.rt.height - num5) < (float)num5 * 0.25f)))
		{
			return;
		}
		if (this.rt != null)
		{
			this.cam.targetTexture = null;
			this.rt.Release();
			UnityEngine.Object.Destroy(this.rt);
		}
		this.rt = new RenderTexture(num4, num5, 24, RenderTextureFormat.ARGB32)
		{
			antiAliasing = 2
		};
		this.rt.Create();
		this.cam.targetTexture = this.rt;
	}

	// Token: 0x06002E93 RID: 11923 RVA: 0x0012BAAC File Offset: 0x00129CAC
	private void Update()
	{
		if (this.pendingUi != null)
		{
			Action action = this.pendingUi;
			this.pendingUi = null;
			action();
		}
		if (this.drag == UIItemPreviewWindow.Drag.None)
		{
			return;
		}
		Vector2 a = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
		if (!Input.GetMouseButton(this.dragButton))
		{
			if (this.drag >= UIItemPreviewWindow.Drag.ResizeTL)
			{
				this.MatchTextureToImage(true);
			}
			this.drag = UIItemPreviewWindow.Drag.None;
			return;
		}
		Vector2 vector = a - this.dragLast;
		this.dragLast = a;
		switch (this.drag)
		{
		case UIItemPreviewWindow.Drag.Rotate:
			this.yaw -= vector.x * 0.6f;
			return;
		case UIItemPreviewWindow.Drag.Orbit:
			this.yaw -= vector.x * 0.6f;
			this.pitch = Mathf.Clamp(this.pitch + vector.y * 0.6f, -89f, 89f);
			return;
		case UIItemPreviewWindow.Drag.Pan:
		{
			float d = 2f * this.CameraDistance() * Mathf.Tan(this.cam.fieldOfView * 0.5f * 0.017453292f) / Mathf.Max(1f, this.imageRect.height);
			this.pan += new Vector2(-vector.x, vector.y) * d;
			return;
		}
		default:
			this.ResizeBy(vector);
			return;
		}
	}

	// Token: 0x06002E94 RID: 11924 RVA: 0x0012BC24 File Offset: 0x00129E24
	private void ResizeBy(Vector2 delta)
	{
		bool flag = this.drag == UIItemPreviewWindow.Drag.ResizeTL || this.drag == UIItemPreviewWindow.Drag.ResizeBL;
		bool flag2 = this.drag == UIItemPreviewWindow.Drag.ResizeTL || this.drag == UIItemPreviewWindow.Drag.ResizeTR;
		float num = this.windowRect.xMin;
		float num2 = this.windowRect.xMax;
		float num3 = this.windowRect.yMin;
		float num4 = this.windowRect.yMax;
		if (flag)
		{
			num = Mathf.Min(num + delta.x, num2 - 200f);
		}
		else
		{
			num2 = Mathf.Max(num2 + delta.x, num + 200f);
		}
		if (flag2)
		{
			num3 = Mathf.Min(num3 + delta.y, num4 - 220f);
		}
		else
		{
			num4 = Mathf.Max(num4 + delta.y, num3 + 220f);
		}
		this.windowRect = Rect.MinMaxRect(num, num3, num2, num4);
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x0012BD00 File Offset: 0x00129F00
	private void LateUpdate()
	{
		if (this.gen == null)
		{
			return;
		}
		if (!this.framed)
		{
			if (this.gen.Ready && this.gen.GO != null)
			{
				this.bounds = UIItemPreviewWindow.ModelBounds(this.gen.GO);
				this.framed = true;
				this.status = "";
			}
			else if ((this.waitLeft -= Time.unscaledDeltaTime) <= 0f)
			{
				this.status = "The model didn't finish loading.";
			}
		}
		if (this.drag == UIItemPreviewWindow.Drag.None)
		{
			this.MatchTextureToImage(false);
		}
		if (this.framed)
		{
			if (this.settleFrames < 5)
			{
				this.settleFrames++;
				this.rigAnchor.localRotation = Quaternion.Euler(0f, 180f, 0f);
				this.bounds = UIItemPreviewWindow.ModelBounds(this.gen.GO);
			}
			this.rigAnchor.localRotation = Quaternion.Euler(0f, 180f + this.yaw, 0f);
			this.PlaceCamera();
			this.cam.Render();
		}
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x0012BE34 File Offset: 0x0012A034
	private static Bounds ModelBounds(GameObject model)
	{
		Renderer[] componentsInChildren = model.GetComponentsInChildren<Renderer>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(model.transform.position + Vector3.up, Vector3.one * 2f);
		}
		Bounds result = componentsInChildren[0].bounds;
		for (int i = 1; i < componentsInChildren.Length; i++)
		{
			result.Encapsulate(componentsInChildren[i].bounds);
		}
		return result;
	}

	// Token: 0x06002E97 RID: 11927 RVA: 0x0012BEA0 File Offset: 0x0012A0A0
	private float CameraDistance()
	{
		float num = Mathf.Tan(this.cam.fieldOfView * 0.5f * 0.017453292f);
		float num2 = (this.rt != null) ? ((float)this.rt.width / (float)this.rt.height) : 1f;
		float num3 = Mathf.Max(this.bounds.extents.x, this.bounds.extents.z);
		float t = Mathf.Abs(Mathf.Sin(this.pitch * 0.017453292f));
		float num4 = Mathf.Max(Mathf.Lerp(this.bounds.extents.y, num3, t), 0.1f);
		float num5 = Mathf.Max(num3, 0.1f);
		float num6 = Mathf.Max(num4 / num, num5 / (num * num2));
		float num7 = Mathf.Max(this.bounds.extents.x, this.bounds.extents.z);
		return (num6 * 1.08f + num7) * this.zoom;
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x0012BFA8 File Offset: 0x0012A1A8
	private void PlaceCamera()
	{
		this.cam.aspect = ((this.rt != null) ? ((float)this.rt.width / (float)this.rt.height) : 1f);
		float num = this.CameraDistance();
		Quaternion rotation = Quaternion.Euler(this.pitch, 0f, 0f);
		Vector3 a = this.bounds.center + rotation * new Vector3(this.pan.x, this.pan.y, 0f);
		this.cam.transform.position = a + rotation * new Vector3(0f, 0f, -num);
		this.cam.transform.rotation = rotation;
		float num2 = Mathf.Max(new float[]
		{
			this.bounds.extents.x,
			this.bounds.extents.y,
			this.bounds.extents.z,
			0.1f
		});
		this.cam.nearClipPlane = Mathf.Max(0.01f, num - num2 * 3f);
		this.cam.farClipPlane = num + num2 * 3f;
	}

	// Token: 0x06002E99 RID: 11929 RVA: 0x0012C100 File Offset: 0x0012A300
	private void OnGUI()
	{
		if (this.windowStyle == null)
		{
			this.panelBg = new Texture2D(1, 1, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
			this.panelBg.SetPixel(0, 0, new Color(0.1f, 0.1f, 0.12f, 0.95f));
			this.panelBg.Apply();
			this.windowStyle = new GUIStyle(GUI.skin.window);
			this.windowStyle.normal.background = (this.windowStyle.onNormal.background = this.panelBg);
			this.bgWarnStyle = new GUIStyle(GUI.skin.label)
			{
				wordWrap = false
			};
			this.bgWarnStyle.normal.textColor = new Color(1f, 0.75f, 0.3f);
		}
		this.windowRect = GUI.Window(1835268, this.windowRect, new GUI.WindowFunction(this.DrawWindow), this.title, this.windowStyle);
		this.bgPicker.DrawPopup(1835284, this.windowRect, this.windowStyle);
		if (this.drag != UIItemPreviewWindow.Drag.None || this.windowRect.Contains(Event.current.mousePosition) || this.bgPicker.PopupContains(Event.current.mousePosition))
		{
			UICamera.externalUIBlock = true;
		}
	}

	// Token: 0x06002E9A RID: 11930 RVA: 0x0012C264 File Offset: 0x0012A464
	private void DrawWindow(int id)
	{
		Event current = Event.current;
		float num = 16f;
		Rect r = new Rect(0f, 0f, num, num);
		Rect r2 = new Rect(this.windowRect.width - num, 0f, num, num);
		Rect r3 = new Rect(0f, this.windowRect.height - num, num, num);
		Rect r4 = new Rect(this.windowRect.width - num, this.windowRect.height - num, num, num);
		if (current.type == EventType.MouseDown && current.button == 0)
		{
			UIItemPreviewWindow.Drag drag = r.Contains(current.mousePosition) ? UIItemPreviewWindow.Drag.ResizeTL : (r2.Contains(current.mousePosition) ? UIItemPreviewWindow.Drag.ResizeTR : (r3.Contains(current.mousePosition) ? UIItemPreviewWindow.Drag.ResizeBL : (r4.Contains(current.mousePosition) ? UIItemPreviewWindow.Drag.ResizeBR : UIItemPreviewWindow.Drag.None)));
			if (drag != UIItemPreviewWindow.Drag.None)
			{
				this.StartDrag(drag, 0);
				current.Use();
			}
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Unlit preview" + (string.IsNullOrEmpty(this.status) ? "" : (" - " + this.status)), Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(new GUIContent("BG", "Background color"), new GUILayoutOption[]
		{
			GUILayout.Width(34f)
		}))
		{
			this.pendingUi = delegate()
			{
				this.showBg = !this.showBg;
			};
		}
		if (GUILayout.Button(new GUIContent("Reset", "Reset turn, tilt, zoom and pan. Left-drag: turn. Right-drag: orbit (turn + tilt). Middle-drag: pan. Scroll: zoom"), new GUILayoutOption[]
		{
			GUILayout.Width(50f)
		}))
		{
			this.ResetView();
		}
		if (GUILayout.Button("X", new GUILayoutOption[]
		{
			GUILayout.Width(24f)
		}))
		{
			UIItemPreviewWindow.Close();
		}
		GUILayout.EndHorizontal();
		if (this.showBg)
		{
			this.DrawBgEditor();
		}
		Rect rect = GUILayoutUtility.GetRect(10f, 10f, new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(true),
			GUILayout.ExpandHeight(true)
		});
		if (current.type == EventType.Repaint)
		{
			this.imageRect = rect;
			if (this.rt != null)
			{
				GUI.DrawTexture(rect, this.rt, ScaleMode.ScaleToFit, false);
			}
		}
		if (current.type == EventType.Repaint)
		{
			UIItemPreviewWindow.DrawGrip(r, true, true);
			UIItemPreviewWindow.DrawGrip(r2, false, true);
			UIItemPreviewWindow.DrawGrip(r3, true, false);
			UIItemPreviewWindow.DrawGrip(r4, false, false);
		}
		if (rect.Contains(current.mousePosition))
		{
			if (current.type == EventType.MouseDown && current.button <= 2)
			{
				this.StartDrag((current.button == 0) ? UIItemPreviewWindow.Drag.Rotate : ((current.button == 1) ? UIItemPreviewWindow.Drag.Orbit : UIItemPreviewWindow.Drag.Pan), current.button);
				current.Use();
			}
			else if (current.type == EventType.ScrollWheel)
			{
				this.zoom = Mathf.Clamp(this.zoom * (1f + current.delta.y * 0.05f), 0.2f, 3f);
				current.Use();
			}
		}
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
		IMGUIColorPicker.DropFocusOnLayoutChange(ref this.lastControlCount);
	}

	// Token: 0x06002E9B RID: 11931 RVA: 0x0012C574 File Offset: 0x0012A774
	private static void DrawGrip(Rect r, bool flipX, bool flipY)
	{
		if (UIItemPreviewWindow.gripTex == null)
		{
			UIItemPreviewWindow.gripTex = new Texture2D(16, 16, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				filterMode = FilterMode.Point
			};
			Color[] array = new Color[256];
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					int num = 15 - j + i;
					bool flag = num >= 2 && num <= 13 && num % 4 >= 2;
					array[i * 16 + j] = (flag ? new Color(0.75f, 0.75f, 0.75f, 0.9f) : Color.clear);
				}
			}
			UIItemPreviewWindow.gripTex.SetPixels(array);
			UIItemPreviewWindow.gripTex.Apply();
		}
		Rect texCoords = new Rect(flipX ? 1f : 0f, flipY ? 1f : 0f, flipX ? -1f : 1f, flipY ? -1f : 1f);
		GUI.DrawTextureWithTexCoords(r, UIItemPreviewWindow.gripTex, texCoords);
	}

	// Token: 0x06002E9C RID: 11932 RVA: 0x0012C68B File Offset: 0x0012A88B
	private void StartDrag(UIItemPreviewWindow.Drag kind, int button)
	{
		this.drag = kind;
		this.dragButton = button;
		this.dragLast = new Vector2(Input.mousePosition.x, (float)Screen.height - Input.mousePosition.y);
	}

	// Token: 0x06002E9D RID: 11933 RVA: 0x0012C6C4 File Offset: 0x0012A8C4
	private void DrawBgEditor()
	{
		if (this.bgPicker.DrawChannel(0, "Background", ref this.bgHex, ref this.bgHsv, this.bgWarnStyle, delegate(Action action)
		{
			this.pendingUi = action;
		}) && IMGUIColorPicker.IsValidHex(this.bgHex))
		{
			if (this.cam != null)
			{
				this.cam.backgroundColor = IMGUIColorPicker.HexToColor(this.bgHex);
			}
			this.SaveBg();
		}
		if (GUILayout.Button("Default", new GUILayoutOption[]
		{
			GUILayout.Width(60f)
		}))
		{
			this.pendingUi = delegate()
			{
				this.SetBg("1F1F24");
				this.SaveBg();
			};
		}
	}

	// Token: 0x06002E9E RID: 11934 RVA: 0x0012C76C File Offset: 0x0012A96C
	private void SaveBg()
	{
		try
		{
			PlayerPrefs.SetString("UIItemPreviewWindow.Bg", this.bgHex);
		}
		catch
		{
		}
	}

	// Token: 0x06002E9F RID: 11935 RVA: 0x0012C7A0 File Offset: 0x0012A9A0
	private void OnDestroy()
	{
		if (this.cam != null)
		{
			this.cam.targetTexture = null;
		}
		if (this.rt != null)
		{
			this.rt.Release();
			UnityEngine.Object.Destroy(this.rt);
		}
		if (this.rigGO != null)
		{
			UnityEngine.Object.Destroy(this.rigGO);
		}
		if (this.panelBg != null)
		{
			UnityEngine.Object.Destroy(this.panelBg);
		}
		this.bgPicker.Dispose();
		if (UIItemPreviewWindow.instance == this)
		{
			UIItemPreviewWindow.instance = null;
		}
	}

	// Token: 0x04002C8B RID: 11403
	private const int PickerWindowId = 1835284;

	// Token: 0x04002C8C RID: 11404
	private const int WindowId = 1835268;

	// Token: 0x04002C8D RID: 11405
	private const int PreviewLayer = 21;

	// Token: 0x04002C8E RID: 11406
	private static readonly Vector3 RigPosition = new Vector3(3000f, 5000f, 0f);

	// Token: 0x04002C8F RID: 11407
	private const float DefaultImage = 300f;

	// Token: 0x04002C90 RID: 11408
	private const float MinWidth = 200f;

	// Token: 0x04002C91 RID: 11409
	private const float MinHeight = 220f;

	// Token: 0x04002C92 RID: 11410
	private const float Gap = 6f;

	// Token: 0x04002C93 RID: 11411
	private const float GripSize = 16f;

	// Token: 0x04002C94 RID: 11412
	private const float RotateSpeed = 0.6f;

	// Token: 0x04002C95 RID: 11413
	private const float MaxPitch = 89f;

	// Token: 0x04002C96 RID: 11414
	private const string BgPref = "UIItemPreviewWindow.Bg";

	// Token: 0x04002C97 RID: 11415
	private const string DefaultBg = "1F1F24";

	// Token: 0x04002C98 RID: 11416
	private static UIItemPreviewWindow instance;

	// Token: 0x04002C99 RID: 11417
	private Rect windowRect = new Rect(0f, 80f, 320f, 364f);

	// Token: 0x04002C9A RID: 11418
	private string title = "";

	// Token: 0x04002C9B RID: 11419
	private string status = "";

	// Token: 0x04002C9C RID: 11420
	private GameObject rigGO;

	// Token: 0x04002C9D RID: 11421
	private Transform rigAnchor;

	// Token: 0x04002C9E RID: 11422
	private Camera cam;

	// Token: 0x04002C9F RID: 11423
	private RenderTexture rt;

	// Token: 0x04002CA0 RID: 11424
	private NPCPreviewGenerator gen;

	// Token: 0x04002CA1 RID: 11425
	private bool framed;

	// Token: 0x04002CA2 RID: 11426
	private int settleFrames;

	// Token: 0x04002CA3 RID: 11427
	private float waitLeft;

	// Token: 0x04002CA4 RID: 11428
	private Bounds bounds;

	// Token: 0x04002CA5 RID: 11429
	private float zoom = 1f;

	// Token: 0x04002CA6 RID: 11430
	private float yaw;

	// Token: 0x04002CA7 RID: 11431
	private float pitch;

	// Token: 0x04002CA8 RID: 11432
	private Vector2 pan;

	// Token: 0x04002CA9 RID: 11433
	private Rect imageRect = new Rect(0f, 0f, 300f, 300f);

	// Token: 0x04002CAA RID: 11434
	private GUIStyle windowStyle;

	// Token: 0x04002CAB RID: 11435
	private Texture2D panelBg;

	// Token: 0x04002CAC RID: 11436
	private string bgHex;

	// Token: 0x04002CAD RID: 11437
	private Vector3 bgHsv;

	// Token: 0x04002CAE RID: 11438
	private bool showBg;

	// Token: 0x04002CAF RID: 11439
	private readonly IMGUIColorPicker bgPicker = new IMGUIColorPicker();

	// Token: 0x04002CB0 RID: 11440
	private GUIStyle bgWarnStyle;

	// Token: 0x04002CB1 RID: 11441
	private Action pendingUi;

	// Token: 0x04002CB2 RID: 11442
	private UIItemPreviewWindow.Drag drag;

	// Token: 0x04002CB3 RID: 11443
	private int dragButton;

	// Token: 0x04002CB4 RID: 11444
	private Vector2 dragLast;

	// Token: 0x04002CB5 RID: 11445
	private object owner;

	// Token: 0x04002CB6 RID: 11446
	private int lastControlCount;

	// Token: 0x04002CB7 RID: 11447
	private static Texture2D gripTex;

	// Token: 0x02000D51 RID: 3409
	private enum Drag
	{
		// Token: 0x04004E10 RID: 19984
		None,
		// Token: 0x04004E11 RID: 19985
		Rotate,
		// Token: 0x04004E12 RID: 19986
		Orbit,
		// Token: 0x04004E13 RID: 19987
		Pan,
		// Token: 0x04004E14 RID: 19988
		ResizeTL,
		// Token: 0x04004E15 RID: 19989
		ResizeTR,
		// Token: 0x04004E16 RID: 19990
		ResizeBL,
		// Token: 0x04004E17 RID: 19991
		ResizeBR
	}
}
