using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001E7 RID: 487
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Popup List")]
public class UIPopupList : UIWidgetContainer
{
	// Token: 0x1700007F RID: 127
	// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0002CE9E File Offset: 0x0002B09E
	// (set) Token: 0x060008F4 RID: 2292 RVA: 0x0002CED9 File Offset: 0x0002B0D9
	public INGUIFont font
	{
		get
		{
			if (!(this.bitmapFont != null))
			{
				return null;
			}
			if (this.bitmapFont is GameObject)
			{
				return (this.bitmapFont as GameObject).GetComponent<UIFont>();
			}
			return this.bitmapFont as INGUIFont;
		}
		set
		{
			this.bitmapFont = (value as UnityEngine.Object);
			this.trueTypeFont = null;
		}
	}

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0002CEF0 File Offset: 0x0002B0F0
	// (set) Token: 0x060008F6 RID: 2294 RVA: 0x0002CF48 File Offset: 0x0002B148
	public UnityEngine.Object ambigiousFont
	{
		get
		{
			if (this.trueTypeFont != null)
			{
				return this.trueTypeFont;
			}
			if (!(this.bitmapFont != null))
			{
				return null;
			}
			if (this.bitmapFont is GameObject)
			{
				return (this.bitmapFont as GameObject).GetComponent<UIFont>();
			}
			return this.bitmapFont;
		}
		set
		{
			if (value is Font)
			{
				this.trueTypeFont = (value as Font);
				this.bitmapFont = null;
				return;
			}
			if (value is INGUIFont)
			{
				this.bitmapFont = value;
				this.trueTypeFont = null;
				return;
			}
			if (value is GameObject)
			{
				this.bitmapFont = (value as GameObject).GetComponent<UIFont>();
				this.trueTypeFont = null;
			}
		}
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x060008F7 RID: 2295 RVA: 0x0002CFA8 File Offset: 0x0002B1A8
	// (set) Token: 0x060008F8 RID: 2296 RVA: 0x0002CFB0 File Offset: 0x0002B1B0
	[Obsolete("Use EventDelegate.Add(popup.onChange, YourCallback) instead, and UIPopupList.current.value to determine the state")]
	public UIPopupList.LegacyEvent onSelectionChange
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

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x060008F9 RID: 2297 RVA: 0x0002CFB9 File Offset: 0x0002B1B9
	public static bool isOpen
	{
		get
		{
			return UIPopupList.current != null && (UIPopupList.mChild != null || UIPopupList.mFadeOutComplete > Time.unscaledTime);
		}
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x060008FA RID: 2298 RVA: 0x0002CFE5 File Offset: 0x0002B1E5
	// (set) Token: 0x060008FB RID: 2299 RVA: 0x0002CFED File Offset: 0x0002B1ED
	public virtual string value
	{
		get
		{
			return this.mSelectedItem;
		}
		set
		{
			this.Set(value, true);
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x060008FC RID: 2300 RVA: 0x0002CFF8 File Offset: 0x0002B1F8
	public virtual object data
	{
		get
		{
			int num = this.items.IndexOf(this.mSelectedItem);
			if (num <= -1 || num >= this.itemData.Count)
			{
				return null;
			}
			return this.itemData[num];
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x060008FD RID: 2301 RVA: 0x0002D038 File Offset: 0x0002B238
	public Action callback
	{
		get
		{
			int num = this.items.IndexOf(this.mSelectedItem);
			if (num <= -1 || num >= this.itemCallbacks.Count)
			{
				return null;
			}
			return this.itemCallbacks[num];
		}
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x060008FE RID: 2302 RVA: 0x0002D078 File Offset: 0x0002B278
	// (set) Token: 0x060008FF RID: 2303 RVA: 0x0002D0B4 File Offset: 0x0002B2B4
	public bool isColliderEnabled
	{
		get
		{
			Collider component = base.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
		set
		{
			Collider component = base.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = value;
				return;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			if (component2 != null)
			{
				component2.enabled = value;
				return;
			}
		}
	}

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x06000900 RID: 2304 RVA: 0x0002D0F1 File Offset: 0x0002B2F1
	protected bool isValid
	{
		get
		{
			return this.ambigiousFont != null;
		}
	}

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x06000901 RID: 2305 RVA: 0x0002D100 File Offset: 0x0002B300
	protected int activeFontSize
	{
		get
		{
			INGUIFont font = this.font;
			if (this.trueTypeFont != null || font == null)
			{
				return this.fontSize;
			}
			if (font == null)
			{
				return this.fontSize;
			}
			return font.defaultSize;
		}
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x06000902 RID: 2306 RVA: 0x0002D13C File Offset: 0x0002B33C
	protected float activeFontScale
	{
		get
		{
			INGUIFont font = this.font;
			if (this.trueTypeFont != null || font == null)
			{
				return 1f;
			}
			if (font == null)
			{
				return 1f;
			}
			return (float)this.fontSize / (float)font.defaultSize;
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x06000903 RID: 2307 RVA: 0x0002D180 File Offset: 0x0002B380
	protected float fitScale
	{
		get
		{
			if (this.separatePanel)
			{
				float num = (float)this.items.Count * ((float)this.fontSize + this.padding.y) + this.padding.y;
				float y = NGUITools.screenSize.y;
				if (num > y)
				{
					return y / num;
				}
			}
			else if (this.mPanel != null && this.mPanel.anchorCamera != null && this.mPanel.anchorCamera.orthographic)
			{
				float num2 = (float)this.items.Count * ((float)this.fontSize + this.padding.y) + this.padding.y;
				float height = this.mPanel.height;
				if (num2 > height)
				{
					return height / num2;
				}
			}
			return 1f;
		}
	}

	// Token: 0x06000904 RID: 2308 RVA: 0x0002D24E File Offset: 0x0002B44E
	public void Set(string value, bool notify = true)
	{
		if (this.mSelectedItem != value)
		{
			this.mSelectedItem = value;
			if (this.mSelectedItem == null)
			{
				return;
			}
			if (notify && this.mSelectedItem != null)
			{
				this.TriggerCallbacks();
			}
			if (!this.keepValue)
			{
				this.mSelectedItem = null;
			}
		}
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x0002D28E File Offset: 0x0002B48E
	public virtual void Clear()
	{
		this.items.Clear();
		this.itemData.Clear();
		this.itemCallbacks.Clear();
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x0002D2B1 File Offset: 0x0002B4B1
	public virtual void AddItem(string text)
	{
		this.items.Add(text);
		this.itemData.Add(text);
		this.itemCallbacks.Add(null);
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x0002D2D7 File Offset: 0x0002B4D7
	public virtual void AddItem(string text, Action del)
	{
		this.items.Add(text);
		this.itemCallbacks.Add(del);
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x0002D2F1 File Offset: 0x0002B4F1
	public virtual void AddItem(string text, object data, Action del = null)
	{
		this.items.Add(text);
		this.itemData.Add(data);
		this.itemCallbacks.Add(del);
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x0002D318 File Offset: 0x0002B518
	public virtual void RemoveItem(string text)
	{
		int num = this.items.IndexOf(text);
		if (num != -1)
		{
			this.items.RemoveAt(num);
			this.itemData.RemoveAt(num);
			if (num < this.itemCallbacks.Count)
			{
				this.itemCallbacks.RemoveAt(num);
			}
		}
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x0002D368 File Offset: 0x0002B568
	public virtual void RemoveItemByData(object data)
	{
		int num = this.itemData.IndexOf(data);
		if (num != -1)
		{
			this.items.RemoveAt(num);
			this.itemData.RemoveAt(num);
			if (num < this.itemCallbacks.Count)
			{
				this.itemCallbacks.RemoveAt(num);
			}
		}
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x0002D3B8 File Offset: 0x0002B5B8
	protected void TriggerCallbacks()
	{
		if (!this.mExecuting)
		{
			this.mExecuting = true;
			UIPopupList uipopupList = UIPopupList.current;
			UIPopupList.current = this;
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
			Action callback = this.callback;
			if (callback != null)
			{
				callback();
			}
			UIPopupList.current = uipopupList;
			this.mExecuting = false;
		}
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x0002D464 File Offset: 0x0002B664
	protected virtual void OnEnable()
	{
		if (EventDelegate.IsValid(this.onChange))
		{
			this.eventReceiver = null;
			this.functionName = null;
		}
		INGUIFont font = this.font;
		if (this.textScale != 0f)
		{
			this.fontSize = ((font != null) ? Mathf.RoundToInt((float)font.defaultSize * this.textScale) : 16);
			this.textScale = 0f;
		}
		if (this.trueTypeFont == null && font != null && font.isDynamic && font.replacement == null)
		{
			this.trueTypeFont = font.dynamicFont;
			this.bitmapFont = null;
		}
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x0002D500 File Offset: 0x0002B700
	public virtual void Start()
	{
		if (this.mStarted)
		{
			return;
		}
		this.mStarted = true;
		if (this.keepValue)
		{
			string value = this.mSelectedItem;
			this.mSelectedItem = null;
			this.value = value;
		}
		else
		{
			this.mSelectedItem = null;
		}
		if (this.textLabel != null)
		{
			EventDelegate.Add(this.onChange, new EventDelegate.Callback(this.textLabel.SetCurrentSelection));
			this.textLabel = null;
		}
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0002D575 File Offset: 0x0002B775
	protected virtual void OnLocalize()
	{
		if (this.isLocalized)
		{
			this.TriggerCallbacks();
		}
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0002D588 File Offset: 0x0002B788
	protected virtual void Highlight(UILabel lbl, bool instant)
	{
		if (this.mHighlight != null)
		{
			this.mHighlightedLabel = lbl;
			Vector3 highlightPosition = this.GetHighlightPosition();
			if (!instant && this.isAnimated)
			{
				TweenPosition.Begin(this.mHighlight.gameObject, 0.1f, highlightPosition).method = UITweener.Method.EaseOut;
				if (!this.mTweening)
				{
					this.mTweening = true;
					base.StartCoroutine("UpdateTweenPosition");
					return;
				}
			}
			else
			{
				this.mHighlight.cachedTransform.localPosition = highlightPosition;
			}
		}
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0002D608 File Offset: 0x0002B808
	protected virtual Vector3 GetHighlightPosition()
	{
		if (this.mHighlightedLabel == null || this.mHighlight == null)
		{
			return Vector3.zero;
		}
		Vector4 border = this.mHighlight.border;
		float num = 1f;
		INGUIAtlas inguiatlas = this.atlas as INGUIAtlas;
		if (inguiatlas != null)
		{
			num = inguiatlas.pixelSize;
		}
		float num2 = border.x * num;
		float y = border.w * num;
		return this.mHighlightedLabel.cachedTransform.localPosition + new Vector3(-num2, y, 1f);
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0002D691 File Offset: 0x0002B891
	protected virtual IEnumerator UpdateTweenPosition()
	{
		if (this.mHighlight != null && this.mHighlightedLabel != null)
		{
			TweenPosition tp = this.mHighlight.GetComponent<TweenPosition>();
			while (tp != null && tp.enabled)
			{
				tp.to = this.GetHighlightPosition();
				yield return null;
			}
			tp = null;
		}
		this.mTweening = false;
		yield break;
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0002D6A0 File Offset: 0x0002B8A0
	protected virtual void OnItemHover(GameObject go, bool isOver)
	{
		if (isOver)
		{
			UILabel component = go.GetComponent<UILabel>();
			this.Highlight(component, false);
		}
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0002D6BF File Offset: 0x0002B8BF
	protected virtual void OnItemPress(GameObject go, bool isPressed)
	{
		if (isPressed && this.selection == UIPopupList.Selection.OnPress)
		{
			this.OnItemClick(go);
		}
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x0002D6D4 File Offset: 0x0002B8D4
	protected virtual void OnItemClick(GameObject go)
	{
		this.Select(go.GetComponent<UILabel>(), true);
		UIEventListener component = go.GetComponent<UIEventListener>();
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
		this.CloseSelf();
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0002D74A File Offset: 0x0002B94A
	private void Select(UILabel lbl, bool instant)
	{
		this.Highlight(lbl, instant);
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0002D754 File Offset: 0x0002B954
	protected virtual void OnNavigate(KeyCode key)
	{
		if (base.enabled && UIPopupList.current == this)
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
			else if (key == KeyCode.DownArrow && num + 1 < this.mLabelList.Count)
			{
				this.Select(this.mLabelList[num + 1], false);
			}
		}
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0002D7E1 File Offset: 0x0002B9E1
	protected virtual void OnKey(KeyCode key)
	{
		if (base.enabled && UIPopupList.current == this && (key == UICamera.current.cancelKey0 || key == UICamera.current.cancelKey1))
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0002D819 File Offset: 0x0002BA19
	protected virtual void OnDisable()
	{
		this.CloseSelf();
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0002D824 File Offset: 0x0002BA24
	protected virtual void OnSelect(bool isSelected)
	{
		if (!isSelected)
		{
			GameObject selectedObject = UICamera.selectedObject;
			if (selectedObject == null || (!(selectedObject == UIPopupList.mChild) && (!(UIPopupList.mChild != null) || !(selectedObject != null) || !NGUITools.IsChild(UIPopupList.mChild.transform, selectedObject.transform))))
			{
				this.CloseSelf();
			}
		}
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x0002D883 File Offset: 0x0002BA83
	public static void Close()
	{
		if (UIPopupList.current != null)
		{
			UIPopupList.current.CloseSelf();
			UIPopupList.current = null;
		}
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x0002D8A4 File Offset: 0x0002BAA4
	public virtual void CloseSelf()
	{
		if (UIPopupList.mChild != null && UIPopupList.current == this)
		{
			base.StopCoroutine("CloseIfUnselected");
			this.mSelection = null;
			this.mLabelList.Clear();
			if (this.isAnimated)
			{
				UIWidget[] componentsInChildren = UIPopupList.mChild.GetComponentsInChildren<UIWidget>();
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
				Collider[] componentsInChildren2 = UIPopupList.mChild.GetComponentsInChildren<Collider>();
				int j = 0;
				int num2 = componentsInChildren2.Length;
				while (j < num2)
				{
					componentsInChildren2[j].enabled = false;
					j++;
				}
				UnityEngine.Object.Destroy(UIPopupList.mChild, 0.15f);
				UIPopupList.mFadeOutComplete = Time.unscaledTime + Mathf.Max(0.1f, 0.15f);
			}
			else
			{
				UnityEngine.Object.Destroy(UIPopupList.mChild);
				UIPopupList.mFadeOutComplete = Time.unscaledTime + 0.1f;
			}
			this.mBackground = null;
			this.mHighlight = null;
			UIPopupList.mChild = null;
			UIPopupList.current = null;
		}
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x0002D9CC File Offset: 0x0002BBCC
	protected virtual void AnimateColor(UIWidget widget)
	{
		Color color = widget.color;
		widget.color = new Color(color.r, color.g, color.b, 0f);
		TweenColor.Begin(widget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x0002DA1C File Offset: 0x0002BC1C
	protected virtual void AnimatePosition(UIWidget widget, bool placeAbove, float bottom)
	{
		Vector3 localPosition = widget.cachedTransform.localPosition;
		Vector3 localPosition2 = placeAbove ? new Vector3(localPosition.x, bottom, localPosition.z) : new Vector3(localPosition.x, 0f, localPosition.z);
		widget.cachedTransform.localPosition = localPosition2;
		TweenPosition.Begin(widget.gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x0002DA88 File Offset: 0x0002BC88
	protected virtual void AnimateScale(UIWidget widget, bool placeAbove, float bottom)
	{
		GameObject gameObject = widget.gameObject;
		Transform cachedTransform = widget.cachedTransform;
		float fitScale = this.fitScale;
		float num = (float)this.activeFontSize * this.activeFontScale + this.mBgBorder * 2f;
		cachedTransform.localScale = new Vector3(fitScale, fitScale * num / (float)widget.height, fitScale);
		TweenScale.Begin(gameObject, 0.15f, Vector3.one).method = UITweener.Method.EaseOut;
		if (placeAbove)
		{
			Vector3 localPosition = cachedTransform.localPosition;
			cachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y - fitScale * (float)widget.height + fitScale * num, localPosition.z);
			TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
		}
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x0002DB40 File Offset: 0x0002BD40
	protected void Animate(UIWidget widget, bool placeAbove, float bottom)
	{
		this.AnimateColor(widget);
		this.AnimatePosition(widget, placeAbove, bottom);
	}

	// Token: 0x06000920 RID: 2336 RVA: 0x0002DB54 File Offset: 0x0002BD54
	protected virtual void OnClick()
	{
		if (this.mOpenFrame == Time.frameCount)
		{
			return;
		}
		if (!(UIPopupList.mChild == null))
		{
			if (this.mHighlightedLabel != null)
			{
				this.OnItemPress(this.mHighlightedLabel.gameObject, true);
			}
			return;
		}
		if (this.openOn == UIPopupList.OpenOn.DoubleClick || this.openOn == UIPopupList.OpenOn.Manual)
		{
			return;
		}
		if (this.openOn == UIPopupList.OpenOn.RightClick && UICamera.currentTouchID != -2)
		{
			return;
		}
		this.Show();
	}

	// Token: 0x06000921 RID: 2337 RVA: 0x0002DBC9 File Offset: 0x0002BDC9
	protected virtual void OnDoubleClick()
	{
		if (this.openOn == UIPopupList.OpenOn.DoubleClick)
		{
			this.Show();
		}
	}

	// Token: 0x06000922 RID: 2338 RVA: 0x0002DBDA File Offset: 0x0002BDDA
	private IEnumerator CloseIfUnselected()
	{
		GameObject selectedObject;
		do
		{
			yield return null;
			selectedObject = UICamera.selectedObject;
		}
		while (!(selectedObject != this.mSelection) || (!(selectedObject == null) && (selectedObject == UIPopupList.mChild || NGUITools.IsChild(UIPopupList.mChild.transform, selectedObject.transform))));
		this.CloseSelf();
		yield break;
	}

	// Token: 0x06000923 RID: 2339 RVA: 0x0002DBEC File Offset: 0x0002BDEC
	public virtual void Show()
	{
		if (!base.enabled || !NGUITools.GetActive(base.gameObject) || !(UIPopupList.mChild == null) || !this.isValid || this.items.Count <= 0)
		{
			this.OnSelect(false);
			return;
		}
		this.mLabelList.Clear();
		base.StopCoroutine("CloseIfUnselected");
		UICamera.selectedObject = (UICamera.hoveredObject ?? base.gameObject);
		this.mSelection = UICamera.selectedObject;
		this.source = this.mSelection;
		if (this.source == null)
		{
			Debug.LogError("Popup list needs a source object...");
			return;
		}
		this.mOpenFrame = Time.frameCount;
		if (this.mPanel == null)
		{
			this.mPanel = UIPanel.Find(base.transform);
			if (this.mPanel == null)
			{
				return;
			}
		}
		UIPopupList.mChild = new GameObject("Drop-down List");
		UIPopupList.mChild.layer = base.gameObject.layer;
		if (this.separatePanel)
		{
			if (base.GetComponent<Collider>() != null)
			{
				UIPopupList.mChild.AddComponent<Rigidbody>().isKinematic = true;
			}
			else if (base.GetComponent<Collider2D>() != null)
			{
				UIPopupList.mChild.AddComponent<Rigidbody2D>().isKinematic = true;
			}
			UIPanel uipanel = UIPopupList.mChild.AddComponent<UIPanel>();
			uipanel.depth = 1000000;
			uipanel.sortingOrder = this.mPanel.sortingOrder;
		}
		UIPopupList.current = this;
		Transform cachedTransform = this.mPanel.cachedTransform;
		Transform transform = UIPopupList.mChild.transform;
		transform.parent = cachedTransform;
		Transform parent = cachedTransform;
		if (this.separatePanel)
		{
			UIRoot uiroot = this.mPanel.GetComponentInParent<UIRoot>();
			if (uiroot == null && UIRoot.list.Count != 0)
			{
				uiroot = UIRoot.list[0];
			}
			if (uiroot != null)
			{
				parent = uiroot.transform;
			}
		}
		Vector3 vector;
		Vector3 vector2;
		if (this.openOn == UIPopupList.OpenOn.Manual && this.mSelection != base.gameObject)
		{
			this.startingPosition = UICamera.lastEventPosition;
			vector = cachedTransform.InverseTransformPoint(this.mPanel.anchorCamera.ScreenToWorldPoint(this.startingPosition));
			vector2 = vector;
			transform.localPosition = vector;
			this.startingPosition = transform.position;
		}
		else
		{
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(cachedTransform, base.transform, false, false);
			vector = bounds.min;
			vector2 = bounds.max;
			transform.localPosition = vector;
			this.startingPosition = transform.position;
		}
		base.StartCoroutine("CloseIfUnselected");
		float fitScale = this.fitScale;
		transform.localRotation = Quaternion.identity;
		transform.localScale = new Vector3(fitScale, fitScale, fitScale);
		int num = this.separatePanel ? 0 : NGUITools.CalculateNextDepth(this.mPanel.gameObject);
		if (this.background2DSprite != null)
		{
			UI2DSprite ui2DSprite = UIPopupList.mChild.AddWidget(num);
			ui2DSprite.sprite2D = this.background2DSprite;
			this.mBackground = ui2DSprite;
		}
		else
		{
			if (!(this.atlas != null))
			{
				return;
			}
			this.mBackground = UIPopupList.mChild.AddSprite(this.atlas as INGUIAtlas, this.backgroundSprite, num);
		}
		bool flag = this.position == UIPopupList.Position.Above;
		if (this.position == UIPopupList.Position.Auto)
		{
			UICamera uicamera = UICamera.FindCameraForLayer(this.mSelection.layer);
			if (uicamera != null)
			{
				flag = (uicamera.cachedCamera.WorldToViewportPoint(this.startingPosition).y < 0.5f);
			}
		}
		this.mBackground.pivot = UIWidget.Pivot.TopLeft;
		this.mBackground.color = this.backgroundColor;
		Vector4 border = this.mBackground.border;
		this.mBgBorder = border.y;
		this.mBackground.cachedTransform.localPosition = new Vector3(0f, flag ? (border.y * 2f - (float)this.overlap) : ((float)this.overlap), 0f);
		if (this.highlight2DSprite != null)
		{
			UI2DSprite ui2DSprite2 = UIPopupList.mChild.AddWidget(num + 1);
			ui2DSprite2.sprite2D = this.highlight2DSprite;
			this.mHighlight = ui2DSprite2;
		}
		else
		{
			if (!(this.atlas != null))
			{
				return;
			}
			this.mHighlight = UIPopupList.mChild.AddSprite(this.atlas as INGUIAtlas, this.highlightSprite, num + 1);
		}
		float num2 = 0f;
		float num3 = 0f;
		if (this.mHighlight.hasBorder)
		{
			num2 = this.mHighlight.border.w;
			num3 = this.mHighlight.border.x;
		}
		this.mHighlight.pivot = UIWidget.Pivot.TopLeft;
		this.mHighlight.color = this.highlightColor;
		float num4 = (float)this.activeFontSize * this.activeFontScale;
		float num5 = num4 + this.padding.y;
		float num6 = 0f;
		float num7 = flag ? (border.y - this.padding.y - (float)this.overlap) : (-this.padding.y - border.y + (float)this.overlap);
		float num8 = border.y * 2f + this.padding.y;
		List<UILabel> list = new List<UILabel>();
		if (!this.items.Contains(this.mSelectedItem))
		{
			this.mSelectedItem = null;
		}
		int i = 0;
		int count = this.items.Count;
		while (i < count)
		{
			string text = this.items[i];
			UILabel uilabel = UIPopupList.mChild.AddWidget(this.mBackground.depth + 2);
			uilabel.name = i.ToString();
			uilabel.pivot = UIWidget.Pivot.TopLeft;
			uilabel.bitmapFont = (this.bitmapFont as INGUIFont);
			uilabel.trueTypeFont = this.trueTypeFont;
			uilabel.fontSize = this.fontSize;
			uilabel.fontStyle = this.fontStyle;
			uilabel.text = (this.isLocalized ? Localization.Get(text, true) : text);
			uilabel.modifier = this.textModifier;
			uilabel.color = this.textColor;
			uilabel.cachedTransform.localPosition = new Vector3(border.x + this.padding.x - uilabel.pivotOffset.x, num7, -1f);
			uilabel.overflowMethod = UILabel.Overflow.ResizeFreely;
			uilabel.alignment = this.alignment;
			uilabel.symbolStyle = NGUIText.SymbolStyle.Colored;
			list.Add(uilabel);
			num8 += num5;
			num7 -= num5;
			num6 = Mathf.Max(num6, uilabel.printedSize.x);
			UIEventListener uieventListener = UIEventListener.Get(uilabel.gameObject);
			uieventListener.onHover = new UIEventListener.BoolDelegate(this.OnItemHover);
			uieventListener.onPress = new UIEventListener.BoolDelegate(this.OnItemPress);
			uieventListener.onClick = new UIEventListener.VoidDelegate(this.OnItemClick);
			uieventListener.parameter = text;
			if (this.mSelectedItem == text || (i == 0 && string.IsNullOrEmpty(this.mSelectedItem)))
			{
				this.Highlight(uilabel, true);
			}
			this.mLabelList.Add(uilabel);
			i++;
		}
		num6 = Mathf.Max(num6, vector2.x - vector.x - (border.x + this.padding.x) * 2f);
		float num9 = num6;
		Vector3 vector3 = new Vector3(num9 * 0.5f, -num4 * 0.5f, 0f);
		Vector3 vector4 = new Vector3(num9, num4 + this.padding.y, 1f);
		int j = 0;
		int count2 = list.Count;
		while (j < count2)
		{
			UILabel uilabel2 = list[j];
			NGUITools.AddWidgetCollider(uilabel2.gameObject);
			uilabel2.autoResizeBoxCollider = false;
			BoxCollider component = uilabel2.GetComponent<BoxCollider>();
			if (component != null)
			{
				vector3.z = component.center.z;
				component.center = vector3;
				component.size = vector4;
			}
			else
			{
				BoxCollider2D component2 = uilabel2.GetComponent<BoxCollider2D>();
				component2.offset = vector3;
				component2.size = vector4;
			}
			j++;
		}
		int width = Mathf.RoundToInt(num6);
		num6 += (border.x + this.padding.x) * 2f;
		num7 -= border.y;
		this.mBackground.width = Mathf.RoundToInt(num6);
		this.mBackground.height = Mathf.RoundToInt(num8);
		int k = 0;
		int count3 = list.Count;
		while (k < count3)
		{
			UILabel uilabel3 = list[k];
			uilabel3.overflowMethod = UILabel.Overflow.ShrinkContent;
			uilabel3.width = width;
			k++;
		}
		float num10 = 2f;
		INGUIAtlas inguiatlas = this.atlas as INGUIAtlas;
		if (inguiatlas != null)
		{
			num10 *= inguiatlas.pixelSize;
		}
		float f = num6 - (border.x + this.padding.x) * 2f + num3 * num10;
		float f2 = num4 + num2 * num10;
		this.mHighlight.width = Mathf.RoundToInt(f);
		this.mHighlight.height = Mathf.RoundToInt(f2);
		if (this.isAnimated)
		{
			this.AnimateColor(this.mBackground);
			if (Time.timeScale == 0f || Time.timeScale >= 0.1f)
			{
				float bottom = num7 + num4;
				this.Animate(this.mHighlight, flag, bottom);
				int l = 0;
				int count4 = list.Count;
				while (l < count4)
				{
					this.Animate(list[l], flag, bottom);
					l++;
				}
				this.AnimateScale(this.mBackground, flag, bottom);
			}
		}
		if (flag)
		{
			float num11 = border.y * fitScale;
			vector.y = vector2.y - border.y * fitScale;
			vector2.y = vector.y + ((float)this.mBackground.height - border.y * 2f) * fitScale;
			vector2.x = vector.x + (float)this.mBackground.width * fitScale;
			transform.localPosition = new Vector3(vector.x, vector2.y - num11, vector.z);
		}
		else
		{
			vector2.y = vector.y + border.y * fitScale;
			vector.y = vector2.y - (float)this.mBackground.height * fitScale;
			vector2.x = vector.x + (float)this.mBackground.width * fitScale;
		}
		UIPanel uipanel2 = this.mPanel;
		for (;;)
		{
			UIRect parent2 = uipanel2.parent;
			if (parent2 == null)
			{
				break;
			}
			UIPanel componentInParent = parent2.GetComponentInParent<UIPanel>();
			if (componentInParent == null)
			{
				break;
			}
			uipanel2 = componentInParent;
		}
		if (cachedTransform != null)
		{
			vector = cachedTransform.TransformPoint(vector);
			vector2 = cachedTransform.TransformPoint(vector2);
			vector = uipanel2.cachedTransform.InverseTransformPoint(vector);
			vector2 = uipanel2.cachedTransform.InverseTransformPoint(vector2);
			float pixelSizeAdjustment = UIRoot.GetPixelSizeAdjustment(base.gameObject);
			vector /= pixelSizeAdjustment;
			vector2 /= pixelSizeAdjustment;
		}
		Vector3 b = uipanel2.CalculateConstrainOffset(vector, vector2);
		Vector3 vector5 = transform.localPosition + b;
		vector5.x = Mathf.Round(vector5.x);
		vector5.y = Mathf.Round(vector5.y);
		transform.localPosition = vector5;
		transform.parent = parent;
	}

	// Token: 0x04000799 RID: 1945
	public static UIPopupList current;

	// Token: 0x0400079A RID: 1946
	protected static GameObject mChild;

	// Token: 0x0400079B RID: 1947
	protected static float mFadeOutComplete;

	// Token: 0x0400079C RID: 1948
	private const float animSpeed = 0.15f;

	// Token: 0x0400079D RID: 1949
	public UnityEngine.Object atlas;

	// Token: 0x0400079E RID: 1950
	public UnityEngine.Object bitmapFont;

	// Token: 0x0400079F RID: 1951
	public Font trueTypeFont;

	// Token: 0x040007A0 RID: 1952
	public int fontSize = 16;

	// Token: 0x040007A1 RID: 1953
	public FontStyle fontStyle;

	// Token: 0x040007A2 RID: 1954
	public string backgroundSprite;

	// Token: 0x040007A3 RID: 1955
	public string highlightSprite;

	// Token: 0x040007A4 RID: 1956
	public Sprite background2DSprite;

	// Token: 0x040007A5 RID: 1957
	public Sprite highlight2DSprite;

	// Token: 0x040007A6 RID: 1958
	public UIPopupList.Position position;

	// Token: 0x040007A7 RID: 1959
	public UIPopupList.Selection selection;

	// Token: 0x040007A8 RID: 1960
	public NGUIText.Alignment alignment = NGUIText.Alignment.Left;

	// Token: 0x040007A9 RID: 1961
	public List<string> items = new List<string>();

	// Token: 0x040007AA RID: 1962
	public List<object> itemData = new List<object>();

	// Token: 0x040007AB RID: 1963
	public List<Action> itemCallbacks = new List<Action>();

	// Token: 0x040007AC RID: 1964
	public Vector2 padding = new Vector3(4f, 4f);

	// Token: 0x040007AD RID: 1965
	public Color textColor = Color.white;

	// Token: 0x040007AE RID: 1966
	public Color backgroundColor = Color.white;

	// Token: 0x040007AF RID: 1967
	public Color highlightColor = new Color(0.88235295f, 0.78431374f, 0.5882353f, 1f);

	// Token: 0x040007B0 RID: 1968
	public bool isAnimated = true;

	// Token: 0x040007B1 RID: 1969
	public bool isLocalized;

	// Token: 0x040007B2 RID: 1970
	public UILabel.Modifier textModifier;

	// Token: 0x040007B3 RID: 1971
	public bool separatePanel = true;

	// Token: 0x040007B4 RID: 1972
	public int overlap;

	// Token: 0x040007B5 RID: 1973
	public UIPopupList.OpenOn openOn;

	// Token: 0x040007B6 RID: 1974
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x040007B7 RID: 1975
	[HideInInspector]
	[SerializeField]
	protected string mSelectedItem;

	// Token: 0x040007B8 RID: 1976
	[HideInInspector]
	[SerializeField]
	protected UIPanel mPanel;

	// Token: 0x040007B9 RID: 1977
	[HideInInspector]
	[SerializeField]
	protected UIBasicSprite mBackground;

	// Token: 0x040007BA RID: 1978
	[HideInInspector]
	[SerializeField]
	protected UIBasicSprite mHighlight;

	// Token: 0x040007BB RID: 1979
	[HideInInspector]
	[SerializeField]
	protected UILabel mHighlightedLabel;

	// Token: 0x040007BC RID: 1980
	[HideInInspector]
	[SerializeField]
	protected List<UILabel> mLabelList = new List<UILabel>();

	// Token: 0x040007BD RID: 1981
	[HideInInspector]
	[SerializeField]
	protected float mBgBorder;

	// Token: 0x040007BE RID: 1982
	[Tooltip("Whether the selection will be persistent even after the popup list is closed. By default the selection is cleared when the popup is closed so that the same selection can be chosen again the next time the popup list is opened. If enabled, the selection will persist, but selecting the same choice in succession will not result in the onChange notification being triggered more than once.")]
	public bool keepValue;

	// Token: 0x040007BF RID: 1983
	[NonSerialized]
	protected GameObject mSelection;

	// Token: 0x040007C0 RID: 1984
	[NonSerialized]
	protected int mOpenFrame;

	// Token: 0x040007C1 RID: 1985
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x040007C2 RID: 1986
	[HideInInspector]
	[SerializeField]
	private string functionName = "OnSelectionChange";

	// Token: 0x040007C3 RID: 1987
	[HideInInspector]
	[SerializeField]
	private float textScale;

	// Token: 0x040007C4 RID: 1988
	[HideInInspector]
	[SerializeField]
	private UILabel textLabel;

	// Token: 0x040007C5 RID: 1989
	[NonSerialized]
	public Vector3 startingPosition;

	// Token: 0x040007C6 RID: 1990
	private UIPopupList.LegacyEvent mLegacyEvent;

	// Token: 0x040007C7 RID: 1991
	[NonSerialized]
	protected bool mExecuting;

	// Token: 0x040007C8 RID: 1992
	[NonSerialized]
	protected bool mStarted;

	// Token: 0x040007C9 RID: 1993
	protected bool mTweening;

	// Token: 0x040007CA RID: 1994
	public GameObject source;

	// Token: 0x02000941 RID: 2369
	[DoNotObfuscateNGUI]
	public enum Position
	{
		// Token: 0x04003CD3 RID: 15571
		Auto,
		// Token: 0x04003CD4 RID: 15572
		Above,
		// Token: 0x04003CD5 RID: 15573
		Below
	}

	// Token: 0x02000942 RID: 2370
	[DoNotObfuscateNGUI]
	public enum Selection
	{
		// Token: 0x04003CD7 RID: 15575
		OnPress,
		// Token: 0x04003CD8 RID: 15576
		OnClick
	}

	// Token: 0x02000943 RID: 2371
	[DoNotObfuscateNGUI]
	public enum OpenOn
	{
		// Token: 0x04003CDA RID: 15578
		ClickOrTap,
		// Token: 0x04003CDB RID: 15579
		RightClick,
		// Token: 0x04003CDC RID: 15580
		DoubleClick,
		// Token: 0x04003CDD RID: 15581
		Manual
	}

	// Token: 0x02000944 RID: 2372
	// (Invoke) Token: 0x06003EC6 RID: 16070
	public delegate void LegacyEvent(string val);
}
