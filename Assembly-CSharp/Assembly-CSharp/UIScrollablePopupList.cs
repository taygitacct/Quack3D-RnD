using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005F8 RID: 1528
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Scrollable Popup List")]
public class UIScrollablePopupList : UIWidgetContainer
{
	// Token: 0x17000468 RID: 1128
	// (get) Token: 0x0600265F RID: 9823 RVA: 0x000E1B8C File Offset: 0x000DFD8C
	// (set) Token: 0x06002660 RID: 9824 RVA: 0x000E1BC0 File Offset: 0x000DFDC0
	public UnityEngine.Object ambigiousFont
	{
		get
		{
			if (this.trueTypeFont != null)
			{
				return this.trueTypeFont;
			}
			if (this.bitmapFont != null)
			{
				return this.bitmapFont;
			}
			return this.font;
		}
		set
		{
			if (value is Font)
			{
				this.trueTypeFont = (value as Font);
				this.bitmapFont = null;
				this.font = null;
				return;
			}
			if (value is UIFont)
			{
				this.bitmapFont = (value as UIFont);
				this.trueTypeFont = null;
				this.font = null;
			}
		}
	}

	// Token: 0x17000469 RID: 1129
	// (get) Token: 0x06002661 RID: 9825 RVA: 0x000E1C12 File Offset: 0x000DFE12
	// (set) Token: 0x06002662 RID: 9826 RVA: 0x000E1C1A File Offset: 0x000DFE1A
	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public UIScrollablePopupList.LegacyEvent onSelectionChange
	{
		get
		{
			return this.mLegacyEvent;
		}
		set
		{
			this.mLegacyEvent = value;
		}
	}

	// Token: 0x1700046A RID: 1130
	// (get) Token: 0x06002663 RID: 9827 RVA: 0x000E1C23 File Offset: 0x000DFE23
	public bool isOpen
	{
		get
		{
			return this.mChild != null;
		}
	}

	// Token: 0x1700046B RID: 1131
	// (get) Token: 0x06002664 RID: 9828 RVA: 0x000E1C31 File Offset: 0x000DFE31
	// (set) Token: 0x06002665 RID: 9829 RVA: 0x000E1C39 File Offset: 0x000DFE39
	public string value
	{
		get
		{
			return this.mSelectedItem;
		}
		set
		{
			this.mSelectedItem = value;
			if (this.mSelectedItem == null)
			{
				return;
			}
			if (this.mSelectedItem != null)
			{
				this.TriggerCallbacks();
			}
		}
	}

	// Token: 0x1700046C RID: 1132
	// (get) Token: 0x06002666 RID: 9830 RVA: 0x000E1C59 File Offset: 0x000DFE59
	// (set) Token: 0x06002667 RID: 9831 RVA: 0x000E1C61 File Offset: 0x000DFE61
	[Obsolete("Use 'value' instead")]
	public string selection
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x1700046D RID: 1133
	// (get) Token: 0x06002668 RID: 9832 RVA: 0x000E1C6C File Offset: 0x000DFE6C
	// (set) Token: 0x06002669 RID: 9833 RVA: 0x000E1C94 File Offset: 0x000DFE94
	private bool handleEvents
	{
		get
		{
			UIKeyNavigation component = base.GetComponent<UIKeyNavigation>();
			return component == null || !component.enabled;
		}
		set
		{
			UIKeyNavigation component = base.GetComponent<UIKeyNavigation>();
			if (component != null)
			{
				component.enabled = !value;
			}
		}
	}

	// Token: 0x1700046E RID: 1134
	// (get) Token: 0x0600266A RID: 9834 RVA: 0x000E1CBB File Offset: 0x000DFEBB
	private bool isValid
	{
		get
		{
			return this.bitmapFont != null || this.trueTypeFont != null;
		}
	}

	// Token: 0x1700046F RID: 1135
	// (get) Token: 0x0600266B RID: 9835 RVA: 0x000E1CD9 File Offset: 0x000DFED9
	private int activeFontSize
	{
		get
		{
			if (!(this.trueTypeFont != null) && !(this.bitmapFont == null))
			{
				return this.bitmapFont.defaultSize;
			}
			return this.fontSize;
		}
	}

	// Token: 0x17000470 RID: 1136
	// (get) Token: 0x0600266C RID: 9836 RVA: 0x000E1D09 File Offset: 0x000DFF09
	private float activeFontScale
	{
		get
		{
			if (!(this.trueTypeFont != null) && !(this.bitmapFont == null))
			{
				return (float)this.fontSize / (float)this.bitmapFont.defaultSize;
			}
			return 1f;
		}
	}

	// Token: 0x0600266D RID: 9837 RVA: 0x000E1D44 File Offset: 0x000DFF44
	protected void TriggerCallbacks()
	{
		if (UIScrollablePopupList.current != this)
		{
			UIScrollablePopupList uiscrollablePopupList = UIScrollablePopupList.current;
			UIScrollablePopupList.current = this;
			if (this.mLegacyEvent != null)
			{
				this.mLegacyEvent(this.mSelectedItem);
			}
			if (EventDelegate.IsValid(this.onChange))
			{
				EventDelegate.Execute(this.onChange);
			}
			else if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
			{
				this.eventReceiver.SendMessage(this.functionName, this.mSelectedItem, SendMessageOptions.DontRequireReceiver);
			}
			UIScrollablePopupList.current = uiscrollablePopupList;
		}
	}

	// Token: 0x0600266E RID: 9838 RVA: 0x000E1DD4 File Offset: 0x000DFFD4
	private void OnEnable()
	{
		if (EventDelegate.IsValid(this.onChange))
		{
			this.eventReceiver = null;
			this.functionName = null;
		}
		if (this.font != null)
		{
			if (this.font.isDynamic)
			{
				this.trueTypeFont = this.font.dynamicFont;
				this.fontStyle = this.font.dynamicFontStyle;
				this.mUseDynamicFont = true;
			}
			else if (this.bitmapFont == null)
			{
				this.bitmapFont = this.font;
				this.mUseDynamicFont = false;
			}
			this.font = null;
		}
		if (this.textScale != 0f)
		{
			this.fontSize = ((this.bitmapFont != null) ? Mathf.RoundToInt((float)this.bitmapFont.defaultSize * this.textScale) : 16);
			this.textScale = 0f;
		}
		if (this.trueTypeFont == null && this.bitmapFont != null && this.bitmapFont.isDynamic)
		{
			this.trueTypeFont = this.bitmapFont.dynamicFont;
			this.bitmapFont = null;
		}
	}

	// Token: 0x0600266F RID: 9839 RVA: 0x000E1EF4 File Offset: 0x000E00F4
	private void OnValidate()
	{
		Font x = this.trueTypeFont;
		UIFont uifont = this.bitmapFont;
		this.bitmapFont = null;
		this.trueTypeFont = null;
		if (x != null && (uifont == null || !this.mUseDynamicFont))
		{
			this.bitmapFont = null;
			this.trueTypeFont = x;
			this.mUseDynamicFont = true;
			return;
		}
		if (!(uifont != null))
		{
			this.trueTypeFont = x;
			this.mUseDynamicFont = true;
			return;
		}
		if (uifont.isDynamic)
		{
			this.trueTypeFont = uifont.dynamicFont;
			this.fontStyle = uifont.dynamicFontStyle;
			this.fontSize = uifont.defaultSize;
			this.mUseDynamicFont = true;
			return;
		}
		this.bitmapFont = uifont;
		this.mUseDynamicFont = false;
	}

	// Token: 0x06002670 RID: 9840 RVA: 0x000E1FA8 File Offset: 0x000E01A8
	private void Start()
	{
		if (this.textLabel != null)
		{
			EventDelegate.Add(this.onChange, new EventDelegate.Callback(this.textLabel.SetCurrentSelection));
			this.textLabel = null;
		}
		if (Application.isPlaying)
		{
			if (string.IsNullOrEmpty(this.mSelectedItem))
			{
				if (this.items.Count > 0)
				{
					this.value = this.items[0];
					return;
				}
			}
			else
			{
				string value = this.mSelectedItem;
				this.mSelectedItem = null;
				this.value = value;
			}
		}
	}

	// Token: 0x06002671 RID: 9841 RVA: 0x000E2031 File Offset: 0x000E0231
	private void OnLocalize()
	{
		if (this.isLocalized)
		{
			this.TriggerCallbacks();
		}
	}

	// Token: 0x06002672 RID: 9842 RVA: 0x000E2044 File Offset: 0x000E0244
	private void Highlight(UILabel lbl, bool instant)
	{
		if (this.mHighlight != null)
		{
			TweenPosition component = lbl.GetComponent<TweenPosition>();
			if (component != null && component.enabled)
			{
				return;
			}
			this.mHighlightedLabel = lbl;
			UISpriteData atlasSprite = this.mHighlight.GetAtlasSprite();
			if (atlasSprite == null)
			{
				return;
			}
			float pixelSize = this.atlas.pixelSize;
			float num = (float)atlasSprite.borderLeft * pixelSize;
			float y = (float)atlasSprite.borderTop * pixelSize;
			Vector3 vector = lbl.cachedTransform.localPosition + new Vector3(-num, y, 1f);
			if (instant || !this.isAnimated)
			{
				this.mHighlight.cachedTransform.localPosition = vector;
				return;
			}
			TweenPosition.Begin(this.mHighlight.gameObject, 0.1f, vector).method = UITweener.Method.EaseOut;
		}
	}

	// Token: 0x06002673 RID: 9843 RVA: 0x000E2110 File Offset: 0x000E0310
	private void OnItemHover(GameObject go, bool isOver)
	{
		if (isOver)
		{
			UILabel component = go.GetComponent<UILabel>();
			this.Highlight(component, false);
		}
	}

	// Token: 0x06002674 RID: 9844 RVA: 0x000E2130 File Offset: 0x000E0330
	private void Select(UILabel lbl, bool instant)
	{
		this.Highlight(lbl, instant);
		UIEventListener component = lbl.gameObject.GetComponent<UIEventListener>();
		this.value = (component.parameter as string);
		UIPlaySound[] components = base.GetComponents<UIPlaySound>();
		int i = 0;
		int num = components.Length;
		while (i < num)
		{
			UIPlaySound uiplaySound = components[i];
			if (uiplaySound.trigger == UIPlaySound.Trigger.OnClick)
			{
				NGUITools.PlaySound(uiplaySound.audioClip, uiplaySound.volume, 1f);
			}
			i++;
		}
		this.Close();
	}

	// Token: 0x06002675 RID: 9845 RVA: 0x000E21A6 File Offset: 0x000E03A6
	private void OnItemPress(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			this.Select(go.GetComponent<UILabel>(), true);
		}
	}

	// Token: 0x06002676 RID: 9846 RVA: 0x000E21B8 File Offset: 0x000E03B8
	private void OnKey(KeyCode key)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.handleEvents)
		{
			int num = this.mLabelList.IndexOf(this.mHighlightedLabel);
			if (num == -1)
			{
				num = 0;
			}
			if (key == KeyCode.UpArrow)
			{
				if (num > 0)
				{
					this.Select(this.mLabelList[num - 1], false);
					return;
				}
			}
			else if (key == KeyCode.DownArrow)
			{
				if (num + 1 < this.mLabelList.Count)
				{
					this.Select(this.mLabelList[num + 1], false);
					return;
				}
			}
			else if (key == KeyCode.Escape)
			{
				this.OnSelect(false);
			}
		}
	}

	// Token: 0x06002677 RID: 9847 RVA: 0x000E2260 File Offset: 0x000E0460
	private void OnSelect(bool isSelected)
	{
		if (!isSelected)
		{
			this.Close();
		}
	}

	// Token: 0x06002678 RID: 9848 RVA: 0x000E226C File Offset: 0x000E046C
	public void Close()
	{
		if (this.mChild != null)
		{
			if (UICamera.hoveredObject && (UICamera.hoveredObject == this.scrollbarSprite.gameObject || UICamera.hoveredObject == this.scrForegroundSprite.gameObject))
			{
				return;
			}
			this.mLabelList.Clear();
			this.handleEvents = false;
			if (this.isAnimated)
			{
				UIWidget[] componentsInChildren = this.mChild.GetComponentsInChildren<UIWidget>();
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UIWidget uiwidget = componentsInChildren[i];
					Color color = uiwidget.color;
					color.a = 0f;
					TweenColor.Begin(uiwidget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
					i++;
				}
				Collider[] componentsInChildren2 = this.mChild.GetComponentsInChildren<Collider>();
				int j = 0;
				int num2 = componentsInChildren2.Length;
				while (j < num2)
				{
					componentsInChildren2[j].enabled = false;
					j++;
				}
				UnityEngine.Object.Destroy(this.mChild, 0.15f);
			}
			else
			{
				UnityEngine.Object.Destroy(this.mChild);
			}
			this.mBackground = null;
			this.mHighlight = null;
			this.mChild = null;
			this.mClippingPanel = null;
			this.scrollbarSprite = null;
			this.scrForegroundSprite = null;
		}
	}

	// Token: 0x06002679 RID: 9849 RVA: 0x000E23A0 File Offset: 0x000E05A0
	private void AnimateColor(UIWidget widget)
	{
		Color color = widget.color;
		widget.color = new Color(color.r, color.g, color.b, 0f);
		TweenColor.Begin(widget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
	}

	// Token: 0x0600267A RID: 9850 RVA: 0x000E23F0 File Offset: 0x000E05F0
	private void AnimatePosition(UIWidget widget, bool placeAbove, float bottom)
	{
		Vector3 localPosition = widget.cachedTransform.localPosition;
		Vector3 localPosition2 = placeAbove ? new Vector3(localPosition.x, bottom, localPosition.z) : new Vector3(localPosition.x, 0f, localPosition.z);
		widget.cachedTransform.localPosition = localPosition2;
		TweenPosition.Begin(widget.gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x0600267B RID: 9851 RVA: 0x000E245C File Offset: 0x000E065C
	private void AnimateScale(UIWidget widget, bool placeAbove, float bottom)
	{
		GameObject gameObject = widget.gameObject;
		Transform cachedTransform = widget.cachedTransform;
		float num = (float)this.activeFontSize * this.activeFontScale + this.mBgBorder * 2f;
		cachedTransform.localScale = new Vector3(1f, num / (float)widget.height, 1f);
		TweenScale.Begin(gameObject, 0.15f, Vector3.one).method = UITweener.Method.EaseOut;
		if (placeAbove)
		{
			Vector3 localPosition = cachedTransform.localPosition;
			cachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y - (float)widget.height + num, localPosition.z);
			TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
		}
	}

	// Token: 0x0600267C RID: 9852 RVA: 0x000E250A File Offset: 0x000E070A
	private void Animate(UIWidget widget, bool placeAbove, float bottom)
	{
		this.AnimateColor(widget);
		this.AnimatePosition(widget, placeAbove, bottom);
	}

	// Token: 0x0600267D RID: 9853 RVA: 0x000E251C File Offset: 0x000E071C
	private void OnClick()
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.mChild == null && this.atlas != null && this.isValid && this.items.Count > 0)
		{
			this.mLabelList.Clear();
			if (this.mPanel == null)
			{
				this.mPanel = UIPanel.Find(base.transform);
				if (this.mPanel == null)
				{
					return;
				}
			}
			this.handleEvents = true;
			Transform transform = base.transform;
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform.parent, transform);
			this.mChild = new GameObject("Drop-down List");
			this.mChild.layer = base.gameObject.layer;
			Transform transform2 = this.mChild.transform;
			transform2.parent = transform.parent;
			transform2.localPosition = bounds.min;
			transform2.localRotation = Quaternion.identity;
			transform2.localScale = Vector3.one;
			this.mBackground = this.mChild.AddSprite(this.atlas, this.backgroundSprite, int.MaxValue);
			this.mBackground.pivot = UIWidget.Pivot.TopLeft;
			this.mBackground.depth = NGUITools.CalculateNextDepth(this.mPanel.gameObject);
			this.mBackground.color = this.backgroundColor;
			this.mBackground.gameObject.name = "SpriteBackground";
			this.mBackground.gameObject.AddComponent<UIDragScrollView>();
			GameObject gameObject = new GameObject("Panel");
			gameObject.layer = base.gameObject.layer;
			Transform transform3 = gameObject.transform;
			transform3.parent = this.mChild.transform;
			transform3.localPosition = Vector3.zero;
			transform3.localRotation = Quaternion.identity;
			transform3.localScale = Vector3.one;
			this.mClippingPanel = gameObject.AddComponent<UIPanel>();
			this.mClippingPanel.clipping = UIDrawCall.Clipping.SoftClip;
			this.mClippingPanel.leftAnchor.target = this.mBackground.transform;
			this.mClippingPanel.rightAnchor.target = this.mBackground.transform;
			this.mClippingPanel.topAnchor.target = this.mBackground.transform;
			this.mClippingPanel.bottomAnchor.target = this.mBackground.transform;
			this.mClippingPanel.ResetAnchors();
			this.mClippingPanel.UpdateAnchors();
			this.mClippingPanel.depth = NGUITools.CalculateNextDepth(this.mPanel.gameObject);
			UIScrollView uiscrollView = gameObject.AddComponent<UIScrollView>();
			uiscrollView.contentPivot = UIWidget.Pivot.TopLeft;
			uiscrollView.movement = UIScrollView.Movement.Vertical;
			uiscrollView.scrollWheelFactor = 0.25f;
			uiscrollView.disableDragIfFits = true;
			uiscrollView.dragEffect = UIScrollView.DragEffect.None;
			uiscrollView.ResetPosition();
			uiscrollView.UpdatePosition();
			uiscrollView.RestrictWithinBounds(true);
			Vector4 border = this.mBackground.border;
			this.mBgBorder = border.y;
			this.mBackground.cachedTransform.localPosition = new Vector3(0f, border.y, 0f);
			this.mHighlight = gameObject.AddSprite(this.atlas, this.highlightSprite, int.MaxValue);
			this.mHighlight.pivot = UIWidget.Pivot.TopLeft;
			this.mHighlight.color = this.highlightColor;
			this.mHighlight.gameObject.name = "Highlighter";
			UISpriteData atlasSprite = this.mHighlight.GetAtlasSprite();
			if (atlasSprite == null)
			{
				return;
			}
			float num = (float)atlasSprite.borderTop;
			float num2 = (float)this.activeFontSize;
			float activeFontScale = this.activeFontScale;
			float num3 = num2 * activeFontScale;
			float num4 = 0f;
			float num5 = -this.padding.y;
			int num6 = (this.bitmapFont != null) ? this.bitmapFont.defaultSize : this.fontSize;
			List<UILabel> list = new List<UILabel>();
			int i = 0;
			int count = this.items.Count;
			while (i < count)
			{
				string text = this.items[i];
				UILabel uilabel = gameObject.AddWidget(int.MaxValue);
				uilabel.pivot = UIWidget.Pivot.TopLeft;
				uilabel.bitmapFont = this.bitmapFont;
				uilabel.trueTypeFont = this.trueTypeFont;
				uilabel.fontSize = num6;
				uilabel.fontStyle = this.fontStyle;
				uilabel.text = (this.isLocalized ? Localization.Get(text, true) : text);
				uilabel.color = this.textColor;
				uilabel.cachedTransform.localPosition = new Vector3(border.x + this.padding.x, num5, -1f);
				uilabel.overflowMethod = UILabel.Overflow.ResizeFreely;
				uilabel.MakePixelPerfect();
				uilabel.gameObject.AddComponent<UIDragScrollView>();
				if (activeFontScale != 1f)
				{
					uilabel.cachedTransform.localScale = Vector3.one * activeFontScale;
				}
				list.Add(uilabel);
				num5 -= num3;
				num5 -= this.padding.y;
				num4 = Mathf.Max(num4, uilabel.printedSize.x);
				UIEventListener uieventListener = UIEventListener.Get(uilabel.gameObject);
				uieventListener.onHover = new UIEventListener.BoolDelegate(this.OnItemHover);
				uieventListener.onPress = new UIEventListener.BoolDelegate(this.OnItemPress);
				uieventListener.parameter = text;
				if (this.mSelectedItem == text || (i == 0 && string.IsNullOrEmpty(this.mSelectedItem)))
				{
					this.Highlight(uilabel, true);
				}
				this.mLabelList.Add(uilabel);
				i++;
			}
			num4 = Mathf.Max(num4, bounds.size.x * activeFontScale - (border.x + this.padding.x) * 2f);
			float num7 = num4 / activeFontScale;
			Vector3 center = new Vector3(num7 * 0.5f, -num2 * 0.5f, 0f);
			Vector3 size = new Vector3(num7, (num3 + this.padding.y) / activeFontScale, 1f);
			int j = 0;
			int count2 = list.Count;
			while (j < count2)
			{
				UILabel uilabel2 = list[j];
				NGUITools.AddWidgetCollider(uilabel2.gameObject);
				uilabel2.autoResizeBoxCollider = false;
				BoxCollider component = uilabel2.GetComponent<BoxCollider>();
				center.z = component.center.z;
				component.center = center;
				component.size = size;
				j++;
			}
			num4 += (border.x + this.padding.x) * 2f;
			num5 -= border.y;
			this.mBackground.width = Mathf.RoundToInt(num4);
			int num8 = Mathf.RoundToInt(-num5 + border.y);
			if (this.maxHeight == 0)
			{
				this.maxHeight = num8;
			}
			this.mBackground.height = ((num8 > this.maxHeight) ? this.maxHeight : num8);
			uiscrollView.ResetPosition();
			uiscrollView.UpdatePosition();
			uiscrollView.RestrictWithinBounds(true, true, true);
			transform3.localPosition = Vector3.zero;
			float num9 = 2f * this.atlas.pixelSize;
			float f = num4 - (border.x + this.padding.x) * 2f + (float)atlasSprite.borderLeft * num9;
			float f2 = num3 + num * num9;
			this.mHighlight.width = Mathf.RoundToInt(f) - 5;
			this.mHighlight.height = Mathf.RoundToInt(f2);
			bool flag = this.position == UIScrollablePopupList.Position.Above;
			if (this.position == UIScrollablePopupList.Position.Auto)
			{
				UICamera uicamera = UICamera.FindCameraForLayer(base.gameObject.layer);
				if (uicamera != null)
				{
					flag = (uicamera.cachedCamera.WorldToViewportPoint(transform.position).y < 0.5f);
				}
			}
			if (this.isAnimated)
			{
				float bottom = num5 + num3;
				this.Animate(this.mHighlight, flag, bottom);
				int k = 0;
				int count3 = list.Count;
				while (k < count3)
				{
					this.Animate(list[k], flag, bottom);
					k++;
				}
				this.AnimateColor(this.mBackground);
				this.AnimateScale(this.mBackground, flag, bottom);
			}
			if (flag)
			{
				transform2.localPosition = new Vector3(bounds.min.x, bounds.min.y + (float)this.mBackground.height + (float)transform.GetComponent<UISprite>().height - border.y, bounds.min.z);
			}
			this.scrollbarSprite = this.mBackground.gameObject.AddSprite(this.scrollbarAtlas, this.scrollbarSpriteName, int.MaxValue);
			this.scrollbarSprite.depth = NGUITools.CalculateNextDepth(this.mPanel.gameObject);
			this.scrollbarSprite.color = this.scrollbarBgDefColour;
			this.scrollbarSprite.gameObject.name = "Scrollbar";
			UIButtonColor uibuttonColor = this.scrollbarSprite.gameObject.AddComponent<UIButtonColor>();
			uibuttonColor.defaultColor = this.scrollbarSprite.color;
			uibuttonColor.hover = this.scrollbarBgHovColour;
			uibuttonColor.pressed = this.scrollbarBgPrsColour;
			NGUITools.AddWidgetCollider(this.scrollbarSprite.gameObject);
			this.scrollbarSprite.leftAnchor.target = this.mBackground.transform;
			this.scrollbarSprite.leftAnchor.relative = 1f;
			this.scrollbarSprite.leftAnchor.absolute = -11;
			this.scrollbarSprite.rightAnchor.target = this.mBackground.transform;
			this.scrollbarSprite.rightAnchor.relative = 1f;
			this.scrollbarSprite.rightAnchor.absolute = -1;
			this.scrollbarSprite.topAnchor.target = this.mBackground.transform;
			this.scrollbarSprite.topAnchor.relative = 1f;
			this.scrollbarSprite.topAnchor.absolute = 0;
			this.scrollbarSprite.bottomAnchor.target = this.mBackground.transform;
			this.scrollbarSprite.bottomAnchor.relative = 0f;
			this.scrollbarSprite.bottomAnchor.absolute = 0;
			this.scrollbarSprite.ResetAnchors();
			this.scrollbarSprite.UpdateAnchors();
			this.scrForegroundSprite = this.scrollbarSprite.gameObject.AddSprite(this.scrollbarAtlas, this.scrollbarForegroundName, int.MaxValue);
			this.scrForegroundSprite.depth = NGUITools.CalculateNextDepth(this.mPanel.gameObject);
			this.scrForegroundSprite.color = this.scrollbarFgDefColour;
			this.scrForegroundSprite.gameObject.name = "Foreground";
			UIButtonColor uibuttonColor2 = this.scrForegroundSprite.gameObject.AddComponent<UIButtonColor>();
			uibuttonColor2.defaultColor = this.scrForegroundSprite.color;
			uibuttonColor2.hover = this.scrollbarFgHovColour;
			uibuttonColor2.pressed = this.scrollbarFgPrsColour;
			NGUITools.AddWidgetCollider(this.scrForegroundSprite.gameObject);
			this.scrForegroundSprite.leftAnchor.target = this.scrollbarSprite.transform;
			this.scrForegroundSprite.rightAnchor.target = this.scrollbarSprite.transform;
			this.scrForegroundSprite.topAnchor.target = this.scrollbarSprite.transform;
			this.scrForegroundSprite.bottomAnchor.target = this.scrollbarSprite.transform;
			this.scrForegroundSprite.ResetAnchors();
			this.scrForegroundSprite.UpdateAnchors();
			UIScrollBar uiscrollBar = this.scrollbarSprite.gameObject.AddComponent<UIScrollBar>();
			uiscrollBar.fillDirection = UIProgressBar.FillDirection.TopToBottom;
			uiscrollBar.backgroundWidget = this.scrollbarSprite;
			uiscrollBar.foregroundWidget = this.scrForegroundSprite;
			uiscrollView.verticalScrollBar = uiscrollBar;
			uiscrollView.ResetPosition();
			uiscrollBar.value = 0f;
		}
	}

	// Token: 0x0400243D RID: 9277
	public static UIScrollablePopupList current;

	// Token: 0x0400243E RID: 9278
	private const float animSpeed = 0.15f;

	// Token: 0x0400243F RID: 9279
	public INGUIAtlas atlas;

	// Token: 0x04002440 RID: 9280
	public INGUIAtlas scrollbarAtlas;

	// Token: 0x04002441 RID: 9281
	public string scrollbarSpriteName;

	// Token: 0x04002442 RID: 9282
	public string scrollbarForegroundName;

	// Token: 0x04002443 RID: 9283
	public UIFont bitmapFont;

	// Token: 0x04002444 RID: 9284
	public Font trueTypeFont;

	// Token: 0x04002445 RID: 9285
	public int fontSize = 16;

	// Token: 0x04002446 RID: 9286
	public FontStyle fontStyle;

	// Token: 0x04002447 RID: 9287
	public string backgroundSprite;

	// Token: 0x04002448 RID: 9288
	public string highlightSprite;

	// Token: 0x04002449 RID: 9289
	public UIScrollablePopupList.Position position;

	// Token: 0x0400244A RID: 9290
	public List<string> items = new List<string>();

	// Token: 0x0400244B RID: 9291
	public Vector2 padding = new Vector3(4f, 4f);

	// Token: 0x0400244C RID: 9292
	public Color textColor = Color.white;

	// Token: 0x0400244D RID: 9293
	public Color backgroundColor = Color.white;

	// Token: 0x0400244E RID: 9294
	public Color highlightColor = new Color(0.88235295f, 0.78431374f, 0.5882353f, 1f);

	// Token: 0x0400244F RID: 9295
	public Color scrollbarBgDefColour;

	// Token: 0x04002450 RID: 9296
	public Color scrollbarBgHovColour;

	// Token: 0x04002451 RID: 9297
	public Color scrollbarBgPrsColour;

	// Token: 0x04002452 RID: 9298
	public Color scrollbarFgDefColour;

	// Token: 0x04002453 RID: 9299
	public Color scrollbarFgHovColour;

	// Token: 0x04002454 RID: 9300
	public Color scrollbarFgPrsColour;

	// Token: 0x04002455 RID: 9301
	public bool isAnimated = true;

	// Token: 0x04002456 RID: 9302
	public bool isLocalized;

	// Token: 0x04002457 RID: 9303
	public int maxHeight = 100;

	// Token: 0x04002458 RID: 9304
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x04002459 RID: 9305
	[HideInInspector]
	[SerializeField]
	private string mSelectedItem;

	// Token: 0x0400245A RID: 9306
	private UIPanel mPanel;

	// Token: 0x0400245B RID: 9307
	private GameObject mChild;

	// Token: 0x0400245C RID: 9308
	private UISprite mBackground;

	// Token: 0x0400245D RID: 9309
	private UISprite mHighlight;

	// Token: 0x0400245E RID: 9310
	private UILabel mHighlightedLabel;

	// Token: 0x0400245F RID: 9311
	private List<UILabel> mLabelList = new List<UILabel>();

	// Token: 0x04002460 RID: 9312
	private float mBgBorder;

	// Token: 0x04002461 RID: 9313
	private UIPanel mClippingPanel;

	// Token: 0x04002462 RID: 9314
	private UISprite scrollbarSprite;

	// Token: 0x04002463 RID: 9315
	private UISprite scrForegroundSprite;

	// Token: 0x04002464 RID: 9316
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x04002465 RID: 9317
	[HideInInspector]
	[SerializeField]
	private string functionName = "OnSelectionChange";

	// Token: 0x04002466 RID: 9318
	[HideInInspector]
	[SerializeField]
	private float textScale;

	// Token: 0x04002467 RID: 9319
	[HideInInspector]
	[SerializeField]
	private UIFont font;

	// Token: 0x04002468 RID: 9320
	[HideInInspector]
	[SerializeField]
	private UILabel textLabel;

	// Token: 0x04002469 RID: 9321
	private UIScrollablePopupList.LegacyEvent mLegacyEvent;

	// Token: 0x0400246A RID: 9322
	private bool mUseDynamicFont;

	// Token: 0x02000BEE RID: 3054
	public enum Position
	{
		// Token: 0x040049A4 RID: 18852
		Auto,
		// Token: 0x040049A5 RID: 18853
		Above,
		// Token: 0x040049A6 RID: 18854
		Below
	}

	// Token: 0x02000BEF RID: 3055
	// (Invoke) Token: 0x06004779 RID: 18297
	public delegate void LegacyEvent(string val);
}
