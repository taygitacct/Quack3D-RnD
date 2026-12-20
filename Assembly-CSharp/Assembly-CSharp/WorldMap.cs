using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006E1 RID: 1761
public class WorldMap : MonoBehaviour
{
	// Token: 0x06003352 RID: 13138 RVA: 0x001692D8 File Offset: 0x001674D8
	private void ParseApopMapDataArgs()
	{
		int num = 0;
		foreach (UINPCDialogOption uinpcdialogOption in UINPCDialog.Instance.gameObject.GetComponentsInChildren<UINPCDialogOption>())
		{
			if (!string.IsNullOrEmpty(uinpcdialogOption.npcia.StrMeta))
			{
				string[] array = uinpcdialogOption.npcia.StrMeta.Split(':', StringSplitOptions.None);
				Vector2? vector = null;
				string text = "";
				foreach (string text2 in array)
				{
					if (text2.ToLower().Contains(this.apopDataArgs[0].ToLower()))
					{
						text = text2.Substring(text2.IndexOf(this.apopDataArgs[0]) + this.apopDataArgs[0].Length).Trim();
					}
					if (text2.ToLower().Contains(this.apopDataArgs[1].ToLower()))
					{
						string[] array3 = text2.Substring(text2.IndexOf(this.apopDataArgs[1]) + this.apopDataArgs[1].Length).Split(',', StringSplitOptions.None);
						float x;
						float y;
						if (array3.Length == 2 && float.TryParse(array3[0].Trim(), out x) && float.TryParse(array3[1].Trim(), out y))
						{
							vector = new Vector2?(new Vector2(x, y));
						}
					}
				}
				if (text == "" || vector == null)
				{
					Debug.LogWarning(uinpcdialogOption.npcia.Label + " failed to parse argument data for the world map. Check that the following StrMeta was entered correctly: " + uinpcdialogOption.npcia.StrMeta + " (Did you use equals, colons, and commas?)");
				}
				else
				{
					if (num > this.mapNodePool.Count)
					{
						this.AddNode();
					}
					this.mapNodePool[num].npcia = uinpcdialogOption.npcia;
					this.mapNodePool[num].mapNodeLabel.text = text;
					this.mapNodePool[num].transform.localPosition = vector.Value;
					this.mapNodePool[num].gameObject.SetActive(true);
					num++;
				}
			}
		}
	}

	// Token: 0x06003353 RID: 13139 RVA: 0x001694F8 File Offset: 0x001676F8
	public void AddNode()
	{
		UINPCDialogOptionWorldMap uinpcdialogOptionWorldMap = UnityEngine.Object.Instantiate<UINPCDialogOptionWorldMap>(this.mapNodePool[0]);
		uinpcdialogOptionWorldMap.gameObject.SetActive(false);
		this.mapNodePool.Add(uinpcdialogOptionWorldMap);
	}

	// Token: 0x06003354 RID: 13140 RVA: 0x0016952F File Offset: 0x0016772F
	public static void InitTravelMap()
	{
		ApopDownloader.GetApops(new List<int>
		{
			417
		}, new Action<List<NPCIA>>(WorldMap.LoadTravelDialog));
	}

	// Token: 0x06003355 RID: 13141 RVA: 0x00169552 File Offset: 0x00167752
	public void Awake()
	{
		if (WorldMap.instance == null)
		{
			WorldMap.instance = this;
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003356 RID: 13142 RVA: 0x00169573 File Offset: 0x00167773
	public void Start()
	{
		this.SetScale();
		this.UIPanel = base.gameObject.GetComponent<UIPanel>();
		this.scrollView = base.gameObject.GetComponent<UIScrollView>();
		base.StartCoroutine("TryLinkingApop");
		this.ResetMap();
	}

	// Token: 0x06003357 RID: 13143 RVA: 0x001695B0 File Offset: 0x001677B0
	public void SetScale()
	{
		this.screenSize = NGUITools.screenSize;
		if (this.screenSize != this.oldScreenSize)
		{
			float num = this.screenSize.x / this.screenSize.y;
			this.UIPanel.baseClipRegion = new Vector4(0f, 0f, 640f * num, 640f);
			this.screenSizeMultiplier = Mathf.Max(1f, this.UIPanel.GetViewSize().x / this.mapScalingThreshold);
			this.mapImage.height = (int)(this.mapScalingThreshold * this.screenSizeMultiplier);
			this.mapImage.width = (int)(this.mapScalingThreshold * this.screenSizeMultiplier);
			this.scrollView.ResetPosition();
			this.mapNodePool[0].transform.parent.localScale = Vector3.one * this.screenSizeMultiplier;
			this.GetBounds();
		}
		this.oldScreenSize = this.screenSize;
	}

	// Token: 0x06003358 RID: 13144 RVA: 0x001696BD File Offset: 0x001678BD
	public static void Show()
	{
		if (WorldMap.instance == null)
		{
			UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/WorldMap"), UIManager.Instance.transform);
			UINPCDialog.Instance.AdjustStartingDepth(500);
		}
	}

	// Token: 0x06003359 RID: 13145 RVA: 0x001696F8 File Offset: 0x001678F8
	public static void LoadTravelDialog(List<NPCIA> loadedApops)
	{
		if (Entities.Instance.me.Level < 10)
		{
			MessageBox.Show("Travel Menu", "Travel menu is available after level 10.", null);
			return;
		}
		if (UIWindow.CurrentWindow is UINPCDialog)
		{
			UIWindow.CurrentWindow.Close();
			return;
		}
		UIWindow.ClearWindows();
		NPCIA apop = ApopMap.GetApop(417);
		if (apop == null)
		{
			Debug.LogError("Travel apop not found in ApopMap!");
			return;
		}
		if (apop.IsRequirementMet())
		{
			UINPCDialog.Load(new List<NPCIA>
			{
				apop
			}, "Travel Menu", null, null, false);
			WorldMap.Show();
			return;
		}
		MessageBox.Show("Travel Menu", "Travel menu is available after completing Death's quests.", null);
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x00169795 File Offset: 0x00167995
	private IEnumerator TryLinkingApop()
	{
		while (!(UINPCDialog.Instance != null))
		{
			yield return new WaitForSeconds(0.25f);
			if (!(UINPCDialog.Instance == null))
			{
				IL_60:
				yield break;
			}
		}
		this.ParseApopMapDataArgs();
		goto IL_60;
	}

	// Token: 0x0600335B RID: 13147 RVA: 0x001697A4 File Offset: 0x001679A4
	public bool CanAPOPGoBack()
	{
		return this.currentAPOPID != this.travelAPOPID && this.targetMapNode != null;
	}

	// Token: 0x0600335C RID: 13148 RVA: 0x001697C4 File Offset: 0x001679C4
	public void GetBounds()
	{
		this.bounds.x = (float)this.mapImage.width - this.UIPanel.width;
		this.bounds.y = (float)this.mapImage.height - this.UIPanel.height;
		this.bounds /= 2f;
	}

	// Token: 0x0600335D RID: 13149 RVA: 0x00169830 File Offset: 0x00167A30
	public void ToggleMapNode(UINPCDialogOptionWorldMap mapNode, bool toggler)
	{
		if (mapNode == null)
		{
			return;
		}
		if (toggler)
		{
			if (mapNode.IsAvailable())
			{
				mapNode.mapNodeEffects.PlayEffectByInt(0);
				mapNode.mapNodeTexture.mainTexture = this.mapNodeTextures[1];
			}
		}
		else
		{
			mapNode.mapNodeEffects.StopEffectByInt(0);
			mapNode.mapNodeTexture.mainTexture = this.mapNodeTextures[0];
		}
		UINPCDialogOptionWorldMap component = mapNode.GetComponent<UINPCDialogOptionWorldMap>();
		if (component == null)
		{
			return;
		}
		component.mapNodeLabel.gameObject.SetActive(toggler);
	}

	// Token: 0x0600335E RID: 13150 RVA: 0x001698B0 File Offset: 0x00167AB0
	public void SetMapFocus(UINPCDialogOptionWorldMap _targetMapNode = null)
	{
		this.currentAPOPID = UINPCDialog.Instance.GetCurrentID();
		if (_targetMapNode == null)
		{
			if (this.currentAPOPID == this.travelAPOPID)
			{
				this.ResetMap();
			}
			return;
		}
		this.ToggleMapNode(this.targetMapNode, false);
		this.targetMapNode = _targetMapNode;
		base.StopAllCoroutines();
		if (this.targetMapNode != null)
		{
			base.StartCoroutine(this.FocusMapToNode(this.targetMapNode.transform.localPosition * this.screenSizeMultiplier));
			this.ToggleMapNode(this.targetMapNode, true);
		}
	}

	// Token: 0x0600335F RID: 13151 RVA: 0x0016994D File Offset: 0x00167B4D
	public void ResetMap()
	{
		this.ToggleMapNode(this.targetMapNode, false);
		base.StopAllCoroutines();
		base.StartCoroutine(this.FocusMapToNode(Vector2.zero));
	}

	// Token: 0x06003360 RID: 13152 RVA: 0x00169974 File Offset: 0x00167B74
	public IEnumerator FocusMapToNode(Vector2 _targetNodePosition)
	{
		if (this.UIPanel == null)
		{
			this.UIPanel = base.gameObject.GetComponent<UIPanel>();
			this.scrollView = base.gameObject.GetComponent<UIScrollView>();
		}
		this.GetBounds();
		_targetNodePosition.x = Mathf.Clamp(_targetNodePosition.x, -this.bounds.x, this.bounds.x);
		_targetNodePosition.y = Mathf.Clamp(_targetNodePosition.y, -this.bounds.y, this.bounds.y);
		Vector2 targetMapPosition = _targetNodePosition - this.UIPanel.clipOffset;
		Vector2 zero = Vector2.zero;
		float lerp = 0f;
		while (Vector2.Distance(this.UIPanel.clipOffset, _targetNodePosition) > 1f && !this.scrollView.isDragging)
		{
			lerp += Time.unscaledDeltaTime;
			Vector2 v = Vector2.Lerp(Vector3.zero, -targetMapPosition, lerp / 2f);
			this.scrollView.MoveRelative(v);
			targetMapPosition = _targetNodePosition - this.UIPanel.clipOffset;
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06003361 RID: 13153 RVA: 0x0016998C File Offset: 0x00167B8C
	private void FixedUpdate()
	{
		if (UINPCDialog.Instance == null)
		{
			UnityEngine.Object.Destroy(WorldMap.instance.gameObject);
		}
		else if (!UINPCDialog.Instance.IsCurrentID(this.currentAPOPID))
		{
			this.currentAPOPID = UINPCDialog.Instance.GetCurrentID();
			if (this.currentAPOPID != this.travelAPOPID)
			{
				try
				{
					this.SetMapFocus(this.mapNodePool.FirstOrDefault((UINPCDialogOptionWorldMap x) => x.npcia.ID == this.currentAPOPID));
					goto IL_7E;
				}
				catch
				{
					this.targetMapNode = null;
					goto IL_7E;
				}
			}
			this.SetMapFocus(null);
		}
		IL_7E:
		this.SetScale();
	}

	// Token: 0x06003362 RID: 13154 RVA: 0x00169A30 File Offset: 0x00167C30
	private void Update()
	{
		if (Session.MyPlayerData.AccessLevel >= 100 && Input.GetButtonDown("Fire2"))
		{
			Vector3 v = Camera.main.ScreenToViewportPoint(Input.mousePosition);
			Vector2 vector = -(this.UIPanel.GetViewSize() / 2f) + this.UIPanel.GetViewSize() * v + this.UIPanel.clipOffset;
			string title = "Map Coordinates";
			string str = "Mouse cursor is at these map coordinates: ";
			Vector2 vector2 = vector;
			MessageBox.Show(title, str + vector2.ToString(), null);
		}
	}

	// Token: 0x04003135 RID: 12597
	public static WorldMap instance;

	// Token: 0x04003136 RID: 12598
	public UIPanel UIPanel;

	// Token: 0x04003137 RID: 12599
	public List<UINPCDialogOptionWorldMap> mapNodes = new List<UINPCDialogOptionWorldMap>();

	// Token: 0x04003138 RID: 12600
	private UINPCDialogOptionWorldMap targetMapNode;

	// Token: 0x04003139 RID: 12601
	[SerializeField]
	private UIScrollView scrollView;

	// Token: 0x0400313A RID: 12602
	public UITexture mapImage;

	// Token: 0x0400313B RID: 12603
	public Texture[] mapNodeTextures;

	// Token: 0x0400313C RID: 12604
	private Vector2 bounds;

	// Token: 0x0400313D RID: 12605
	private int currentAPOPID = -1;

	// Token: 0x0400313E RID: 12606
	private readonly int travelAPOPID = 417;

	// Token: 0x0400313F RID: 12607
	private readonly string[] apopDataArgs = new string[]
	{
		"mapnodename=",
		"mapnodecoords="
	};

	// Token: 0x04003140 RID: 12608
	public List<UINPCDialogOptionWorldMap> mapNodePool = new List<UINPCDialogOptionWorldMap>();

	// Token: 0x04003141 RID: 12609
	private float screenSizeMultiplier = 1f;

	// Token: 0x04003142 RID: 12610
	private Vector2 screenSize;

	// Token: 0x04003143 RID: 12611
	private Vector2 oldScreenSize;

	// Token: 0x04003144 RID: 12612
	private readonly float mapScalingThreshold = 1600f;
}
